using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Enums;
using AwesomeAssertions;

namespace ApgarCodeScoringTool.UnitTest.Analysers;

[TestFixture]
public class CyclomaticComplexityAnalyserTest
{
    private CyclomaticComplexityAnalyser _sut;

    [SetUp]
    public void SetUp()
    {
        _sut = new CyclomaticComplexityAnalyser();
    }

    [TestCase(null)]
    [TestCase("    ")]
    public void CyclomaticComplexityAnalyser_WhenFileContentIsNullOrEmpty_Throws(string? fileContent)
    {
        var act = () => _sut.Analyse(fileContent!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_FileContentOnlyContainsComments_ReturnsExpectedResult()
    {
        const string onlyCommentsContent = """
                                             // Comment0
                                             // Comment1
                                             // Comment2
                                             // Comment3
                                             // Comment4
                                             // Comment5
                                             // Comment6
                                           """;

        var actual = _sut.Analyse(onlyCommentsContent);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void CyclomaticComplexityAnalyser_FileContentIsDifferentLanguage_Throws()
    {
        const string pythonCode = """
                                    class program:
                                        
                                        def calculate():
                                            calculation = 1 + 2
                                            return calculation
                                        
                                        def print():
                                            num = calculate()
                                            print(num)
                                  """;

        var act = () => _sut.Analyse(pythonCode);

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_WhenFileContentHasSyntaxErrors_Throws()
    {
        const string syntaxErrorCode = """
                                        namespace ApgarCodeScoringTool.Models;

                                        public class AnalyserResult
                                        {
                                           public required string AnalyserName { get; init;
                                           public int Score { get; init; }
                                        }
                                       """;

        var act = () => _sut.Analyse(syntaxErrorCode);

        act.Should().Throw<InvalidDataException>();
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasLowComplexity_ReturnsExpected()
    {
        const string lowComplexityClass = """

                                             public class SimpleClass
                                             {
                                                 public void Method1(int x)
                                                 {
                                                     if (x > 0)           // Complexity = 2
                                                     {
                                                         Console.WriteLine(x);
                                                     }
                                                 }
                                                 
                                                 public void Method2(string name)
                                                 {
                                                     if (string.IsNullOrEmpty(name))  // Complexity = 2
                                                     {
                                                         throw new ArgumentException();
                                                     }
                                                 }
                                                 
                                                 public void Method3(bool flag)
                                                 {
                                                     if (flag)            // Complexity = 2
                                                     {
                                                         DoSomething();
                                                     }
                                                 }
                                                 
                                                 public int Method4(int a, int b)
                                                 {
                                                     return a + b;        // Complexity = 1
                                                 }
                                             }
                                             """;

        var actual = _sut.Analyse(lowComplexityClass);

        actual.Score.Should().Be(ApgarScore.Ideal);
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasMediumComplexity_ReturnsExpected()
    {
        const string mediumComplexityClass = """

                                              public class MixedClass
                                              {
                                                  public void SimpleMethod(int x)
                                                  {
                                                      if (x > 0)                       // Complexity = 2
                                                      {
                                                          Console.WriteLine(x);
                                                      }
                                                  }
                                                  
                                                  public void ModerateMethod(Order order)
                                                  {
                                                      if (order == null)               // +1
                                                      {
                                                          return;
                                                      }
                                                      
                                                      if (order.Items.Count > 0)       // +1
                                                      {
                                                          foreach (var item in order.Items)  // +1
                                                          {
                                                              if (item.IsValid)        // +1
                                                              {
                                                                  ProcessItem(item);
                                                              }
                                                              else                     // +1
                                                              {
                                                                  LogError(item);
                                                              }
                                                          }
                                                      }
                                                      
                                                      if (order.Status == Status.Pending)  // +1
                                                      {
                                                          SubmitOrder(order);
                                                      }
                                                      else if (order.Status == Status.Processing)  // +1
                                                      {
                                                          UpdateOrder(order);
                                                      }
                                                      // Complexity = 8
                                                  }
                                                  
                                                  public void AnotherModerate(User user)
                                                  {
                                                      if (user.IsActive)               // +1
                                                      {
                                                          if (user.IsPremium)          // +1
                                                          {
                                                              if (user.HasCredits)     // +1
                                                              {
                                                                  ApplyDiscount();
                                                              }
                                                          }
                                                      }
                                                      
                                                      try
                                                      {
                                                          SaveUser(user);
                                                      }
                                                      catch (Exception ex)             // +1
                                                      {
                                                          LogError(ex);
                                                      }
                                                      // Complexity = 5
                                                  }
                                              }
                                              """;

        var actual = _sut.Analyse(mediumComplexityClass);

        actual.Score.Should().Be(ApgarScore.Acceptable);
    }

    [Test]
    public void CyclomaticComplexityAnalyser_fileContentHasHighComplexity_ReturnsExpected()
    {
        const string highComplexityClass = """

                                        public class OneTerribleMethod
                                        {
                                            public void SimpleMethod1()
                                            {
                                                Console.WriteLine("Hello");    // Complexity = 1
                                            }
                                            
                                            public void SimpleMethod2(int x)
                                            {
                                                if (x > 0)                       // Complexity = 2
                                                {
                                                    Console.WriteLine(x);
                                                }
                                            }
                                            
                                            public void TerribleMethod(Order order, User user)
                                            {
                                                if (order == null || user == null)           // +1 if, +1 ||
                                                {
                                                    throw new ArgumentException();
                                                }
                                                
                                                if (order.Status == Status.Pending)          // +1
                                                {
                                                    if (order.Amount > 1000)                 // +1
                                                    {
                                                        if (user.IsPremium)                  // +1
                                                        {
                                                            order.Discount = 0.2m;
                                                        }
                                                        else if (user.IsRegular)             // +1
                                                        {
                                                            order.Discount = 0.1m;
                                                        }
                                                        else                                 // +1
                                                        {
                                                            order.Discount = 0;
                                                        }
                                                    }
                                                    
                                                    foreach (var item in order.Items)        // +1
                                                    {
                                                        if (item.IsValid)                    // +1
                                                        {
                                                            if (item.Stock > 0)              // +1
                                                            {
                                                                item.Reserved = true;
                                                            }
                                                            else                             // +1
                                                            {
                                                                item.BackOrdered = true;
                                                            }
                                                        }
                                                    }
                                                    
                                                    if (order.ShippingAddress != null)       // +1
                                                    {
                                                        if (order.Country == "DE")           // +1
                                                        {
                                                            order.ShippingCost = 5;
                                                        }
                                                        else if (order.Country == "AT")      // +1
                                                        {
                                                            order.ShippingCost = 7;
                                                        }
                                                        else if (order.Country == "CH")      // +1
                                                        {
                                                            order.ShippingCost = 9;
                                                        }
                                                        else                                 // +1
                                                        {
                                                            order.ShippingCost = 15;
                                                        }
                                                    }
                                                    
                                                    try
                                                    {
                                                        SaveOrder(order);
                                                    }
                                                    catch (DatabaseException ex)             // +1
                                                    {
                                                        LogError(ex);
                                                    }
                                                    catch (NetworkException ex)              // +1
                                                    {
                                                        RetryLater();
                                                    }
                                                }
                                                else if (order.Status == Status.Shipped)     // +1
                                                {
                                                    if (order.TrackingNumber != null)        // +1
                                                    {
                                                        NotifyCustomer();
                                                    }
                                                }
                                                // Complexity = 1 + 22 = 23
                                            }
                                        }
                                        """;

        var actual = _sut.Analyse(highComplexityClass);

        actual.Score.Should().Be(ApgarScore.Poor);
    }
}