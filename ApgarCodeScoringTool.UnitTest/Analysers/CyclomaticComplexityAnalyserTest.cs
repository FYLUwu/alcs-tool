using ApgarCodeScoringTool.Analysers;
using ApgarCodeScoringTool.Enums;
using AwesomeAssertions;

namespace ApgarCodeScoringTool.UnitTest.Analysers;

[TestFixture]
public class CyclomaticComplexityAnalyserTest  // ToDo: Extract testCode into */TestData/
{
    [SetUp]
    public void SetUp()
    {
        _sut = new CyclomaticComplexityAnalyser();
    }

    private CyclomaticComplexityAnalyser _sut;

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
                                             using System;
                                             using System.Collections.Generic;

                                             public class CompleteTest
                                             {
                                                 public void Method1_IfAndElse(int x)
                                                 {
                                                     if (x > 0)                          // IfStatement
                                                     {
                                                         Console.WriteLine("Positive");
                                                     }
                                                     else                                 // ElseClause
                                                     {
                                                         Console.WriteLine("Negative");
                                                     }
                                                 }
                                                 
                                                 public string Method2_TernaryAndCoalesce(int? value, string fallback)
                                                 {
                                                     var result = value > 10 ? "High" : "Low";  // ConditionalExpression (ternary)
                                                     var name = fallback ?? "Default";           // CoalesceExpression (??)
                                                     return result;
                                                 }
                                                 
                                                 public void Method3_Loops(List<int> numbers)
                                                 {
                                                     for (int i = 0; i < 10; i++)        // ForStatement
                                                     {
                                                         Console.WriteLine(i);
                                                     }
                                                     
                                                     foreach (var num in numbers)         // ForEachStatement
                                                     {
                                                         Console.WriteLine(num);
                                                     }
                                                     
                                                     int counter = 0;
                                                     while (counter < 5)                  // WhileStatement
                                                     {
                                                         counter++;
                                                     }
                                                     
                                                     do                                   // DoStatement
                                                     {
                                                         counter--;
                                                     } while (counter > 0);
                                                 }
                                                 
                                                 public void Method4_Switch(int value)
                                                 {
                                                     switch (value)
                                                     {
                                                         case 1:                          // CaseSwitchLabel + SwitchSection
                                                             Console.WriteLine("One");
                                                             break;
                                                         case 2:                          // CaseSwitchLabel + SwitchSection
                                                             Console.WriteLine("Two");
                                                             break;
                                                         case 3:                          // CaseSwitchLabel + SwitchSection
                                                             Console.WriteLine("Three");
                                                             break;
                                                         default:                         // SwitchSection
                                                             Console.WriteLine("Other");
                                                             break;
                                                     }
                                                 }
                                                 
                                                 public void Method5_ExceptionHandling()
                                                 {
                                                     try
                                                     {
                                                         throw new Exception();
                                                     }
                                                     catch (InvalidOperationException ex)  // CatchClause
                                                     {
                                                         Console.WriteLine("Invalid");
                                                     }
                                                     catch (ArgumentException ex)          // CatchClause
                                                     {
                                                         Console.WriteLine("Argument");
                                                     }
                                                     catch (Exception ex)                  // CatchClause
                                                     {
                                                         Console.WriteLine("General");
                                                     }
                                                 }
                                                 
                                                 public bool Method6_LogicalOperators(int x, bool flag, string name)
                                                 {
                                                     if (x > 0 && flag)                    // IfStatement + LogicalAndExpression
                                                     {
                                                         return true;
                                                     }
                                                     
                                                     if (name == null || name.Length == 0) // IfStatement + LogicalOrExpression
                                                     {
                                                         return false;
                                                     }
                                                     
                                                     return x > 10 && x < 100 || flag;     // LogicalAndExpression + LogicalOrExpression
                                                 }
                                                 
                                                 public void Method7_Combined(Order order, User user)
                                                 {
                                                     if (order != null && user != null)    // If + &&
                                                     {
                                                         if (order.Amount > 100)           // If
                                                         {
                                                             var discount = user.IsPremium ? 0.2 : 0.1;  // Ternary
                                                             
                                                             foreach (var item in order.Items)  // ForEach
                                                             {
                                                                 if (item.IsValid)         // If
                                                                 {
                                                                     ProcessItem(item);
                                                                 }
                                                                 else                       // Else
                                                                 {
                                                                     LogError(item);
                                                                 }
                                                             }
                                                         }
                                                         else if (order.Amount > 50)       // If (else if = if)
                                                         {
                                                             ApplySmallDiscount();
                                                         }
                                                         
                                                         try
                                                         {
                                                             SaveOrder(order);
                                                         }
                                                         catch (Exception ex)              // Catch
                                                         {
                                                             HandleError(ex);
                                                         }
                                                     }
                                                 }
                                             }

                                             public class Order 
                                             { 
                                                 public decimal Amount { get; set; }
                                                 public List<Item> Items { get; set; }
                                             }

                                             public class User 
                                             { 
                                                 public bool IsPremium { get; set; }
                                             }

                                             public class Item 
                                             { 
                                                 public bool IsValid { get; set; }
                                             }
                                             """;

        var actual = _sut.Analyse(highComplexityClass);

        actual.Score.Should().Be(ApgarScore.Poor);
    }
}