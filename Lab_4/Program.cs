using System;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab4
{
    internal class Program
    {
        const string ReadFilePath = "L3_18T.txt";
        const string ResultFile = "Results.txt";
        const string AnalysisFile = "Analysis.txt";

        static void Main(string[] args)
        {
            string delims = " ,V.;:-_!?[]v()@";
            ProcessResult(ReadFilePath, ResultFile, AnalysisFile, delims);
            Console.WriteLine("Processing complete. Check Results.txt and Analysis.txt for output.");
        }

        /// <summary>
        /// Separates the words in the specified line into odd- and even-length groups, appending odd-length words to one
        /// StringBuilder and even-length words to another, then concatenates the even-length words to the end of the
        /// odd-length words.
        /// </summary>
        /// <param name="line">The input string to analyze. Words are separated based on whitespace and common punctuation.</param>
        /// <param name="sb">A StringBuilder to which odd-length words and their delimiters are appended, followed by the even-length
        /// words at the end.</param>
        /// <param name="evenwords">A StringBuilder to which even-length words and their delimiters are appended before being concatenated to the
        /// end of sb.</param>
        static void Analysis(string line, StringBuilder sb, StringBuilder evenwords, string delims)
        {

            string Delims = delims.Replace("-", "\\-").Replace("]", "\\]").Replace("[", "\\[");
            string pattern = $@"(\w+)([{Delims}]+)?";

            MatchCollection matches = Regex.Matches(line, pattern);

            foreach (Match match in matches)
            {
                string word = match.Groups[1].Value;
                string delimiter = match.Groups[2].Value;

                if (word.Length % 2 == 0)
                    evenwords.Append(word + delimiter);
                else
                    sb.Append(word + delimiter);
            }

            sb.Append(evenwords); // moves even-lettered words to the end
        }

        /// <summary>
        /// Processes the contents of a text file, writing odd-length words to a result file and even-length words with
        /// line numbers to an analysis file.
        /// </summary>
        /// <param name="ReadFilePath">The path to the input text file to be read. The file must exist and be encoded in UTF-8.</param>
        /// <param name="ResultFile">The path to the file where odd-length words will be appended. If the file does not exist, it will be
        /// created.</param>
        /// <param name="AnalysisFile">The path to the file where even-length words, along with their corresponding line numbers, will be written.
        /// This file will be overwritten if it already exists.</param>
        static void ProcessResult(string ReadFilePath, string ResultFile, string AnalysisFile, string delimiter)
        {
            using (StreamReader sr = new StreamReader(ReadFilePath, Encoding.UTF8))
            using (StreamWriter swResult = new StreamWriter(ResultFile, false, Encoding.UTF8))  // Append to ResultFile
            using (StreamWriter swAnalysis = new StreamWriter(AnalysisFile, false, Encoding.UTF8))  // Overwrite AnalysisFile
            {
                string line;
                int lineNumber = 1;

                // Write the table header for AnalysisFile
                swAnalysis.WriteLine(new string('-', 50));
                swAnalysis.WriteLine("{0,-10}  {1,-40}", "Line No.", "Moved Word(s)");
                swAnalysis.WriteLine(new string('-', 50));

                // Process each line
                while ((line = sr.ReadLine()) != null)
                {
                    StringBuilder sb = new StringBuilder();
                    StringBuilder evenwords = new StringBuilder();

                    // Analyze the line for even
                    Analysis(line, sb, evenwords, delimiter);


                    swResult.WriteLine(sb.ToString());

                    // Write the even-length words with line number to the AnalysisFile
                    if (evenwords.Length > 0)  // Only write if there are even-length words
                    {
                        swAnalysis.WriteLine("{0,-10}  {1}", lineNumber, evenwords.ToString());
                    }

                    lineNumber++;  // Increment line number
                }

                swAnalysis.WriteLine(new string('-', 50));
            }
        }
    }
}
using System;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab4
{
    internal class Program
    {
        const string ReadFilePath = "L3_18T.txt";
        const string ResultFile = "Results.txt";
        const string AnalysisFile = "Analysis.txt";

        static void Main(string[] args)
        {
            string delims = " ,V.;:-_!?[]v()@";
            ProcessResult(ReadFilePath, ResultFile, AnalysisFile, delims);
            Console.WriteLine("Processing complete. Check Results.txt and Analysis.txt for output.");
        }

        /// <summary>
        /// Separates the words in the specified line into odd- and even-length groups, appending odd-length words to one
        /// StringBuilder and even-length words to another, then concatenates the even-length words to the end of the
        /// odd-length words.
        /// </summary>
        /// <param name="line">The input string to analyze. Words are separated based on whitespace and common punctuation.</param>
        /// <param name="sb">A StringBuilder to which odd-length words and their delimiters are appended, followed by the even-length
        /// words at the end.</param>
        /// <param name="evenwords">A StringBuilder to which even-length words and their delimiters are appended before being concatenated to the
        /// end of sb.</param>
        static void Analysis(string line, StringBuilder sb, StringBuilder evenwords, string delims)
        {

            string Delims = delims.Replace("-", "\\-").Replace("]", "\\]").Replace("[", "\\[");
            string pattern = $@"(\w+)([{Delims}]+)?";

            MatchCollection matches = Regex.Matches(line, pattern);

            foreach (Match match in matches)
            {
                string word = match.Groups[1].Value;
                string delimiter = match.Groups[2].Value;

                if (word.Length % 2 == 0)
                    evenwords.Append(word + delimiter);
                else
                    sb.Append(word + delimiter);
            }

            sb.Append(evenwords); // moves even-lettered words to the end
        }

        /// <summary>
        /// Processes the contents of a text file, writing odd-length words to a result file and even-length words with
        /// line numbers to an analysis file.
        /// </summary>
        /// <param name="ReadFilePath">The path to the input text file to be read. The file must exist and be encoded in UTF-8.</param>
        /// <param name="ResultFile">The path to the file where odd-length words will be appended. If the file does not exist, it will be
        /// created.</param>
        /// <param name="AnalysisFile">The path to the file where even-length words, along with their corresponding line numbers, will be written.
        /// This file will be overwritten if it already exists.</param>
        static void ProcessResult(string ReadFilePath, string ResultFile, string AnalysisFile, string delimiter)
        {
            using (StreamReader sr = new StreamReader(ReadFilePath, Encoding.UTF8))
            using (StreamWriter swResult = new StreamWriter(ResultFile, false, Encoding.UTF8))  // Append to ResultFile
            using (StreamWriter swAnalysis = new StreamWriter(AnalysisFile, false, Encoding.UTF8))  // Overwrite AnalysisFile
            {
                string line;
                int lineNumber = 1;

                // Write the table header for AnalysisFile
                swAnalysis.WriteLine(new string('-', 50));
                swAnalysis.WriteLine("{0,-10}  {1,-40}", "Line No.", "Moved Word(s)");
                swAnalysis.WriteLine(new string('-', 50));

                // Process each line
                while ((line = sr.ReadLine()) != null)
                {
                    StringBuilder sb = new StringBuilder();
                    StringBuilder evenwords = new StringBuilder();

                    // Analyze the line for even
                    Analysis(line, sb, evenwords, delimiter);


                    swResult.WriteLine(sb.ToString());

                    // Write the even-length words with line number to the AnalysisFile
                    if (evenwords.Length > 0)  // Only write if there are even-length words
                    {
                        swAnalysis.WriteLine("{0,-10}  {1}", lineNumber, evenwords.ToString());
                    }

                    lineNumber++;  // Increment line number
                }

                swAnalysis.WriteLine(new string('-', 50));
            }
        }
    }
}
using System;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab4
{
    internal class Program
    {
        const string ReadFilePath = "L3_18T.txt";
        const string ResultFile = "Results.txt";
        const string AnalysisFile = "Analysis.txt";

        static void Main(string[] args)
        {
            string delims = " ,V.;:-_!?[]v()@";
            ProcessResult(ReadFilePath, ResultFile, AnalysisFile, delims);
            Console.WriteLine("Processing complete. Check Results.txt and Analysis.txt for output.");
        }

        /// <summary>
        /// Separates the words in the specified line into odd- and even-length groups, appending odd-length words to one
        /// StringBuilder and even-length words to another, then concatenates the even-length words to the end of the
        /// odd-length words.
        /// </summary>
        /// <param name="line">The input string to analyze. Words are separated based on whitespace and common punctuation.</param>
        /// <param name="sb">A StringBuilder to which odd-length words and their delimiters are appended, followed by the even-length
        /// words at the end.</param>
        /// <param name="evenwords">A StringBuilder to which even-length words and their delimiters are appended before being concatenated to the
        /// end of sb.</param>
        static void Analysis(string line, StringBuilder sb, StringBuilder evenwords, string delims)
        {

            string Delims = delims.Replace("-", "\\-").Replace("]", "\\]").Replace("[", "\\[");
            string pattern = $@"(\w+)([{Delims}]+)?";

            MatchCollection matches = Regex.Matches(line, pattern);

            foreach (Match match in matches)
            {
                string word = match.Groups[1].Value;
                string delimiter = match.Groups[2].Value;

                if (word.Length % 2 == 0)
                    evenwords.Append(word + delimiter);
                else
                    sb.Append(word + delimiter);
            }

            sb.Append(evenwords); // moves even-lettered words to the end
        }

        /// <summary>
        /// Processes the contents of a text file, writing odd-length words to a result file and even-length words with
        /// line numbers to an analysis file.
        /// </summary>
        /// <param name="ReadFilePath">The path to the input text file to be read. The file must exist and be encoded in UTF-8.</param>
        /// <param name="ResultFile">The path to the file where odd-length words will be appended. If the file does not exist, it will be
        /// created.</param>
        /// <param name="AnalysisFile">The path to the file where even-length words, along with their corresponding line numbers, will be written.
        /// This file will be overwritten if it already exists.</param>
        static void ProcessResult(string ReadFilePath, string ResultFile, string AnalysisFile, string delimiter)
        {
            using (StreamReader sr = new StreamReader(ReadFilePath, Encoding.UTF8))
            using (StreamWriter swResult = new StreamWriter(ResultFile, false, Encoding.UTF8))  // Append to ResultFile
            using (StreamWriter swAnalysis = new StreamWriter(AnalysisFile, false, Encoding.UTF8))  // Overwrite AnalysisFile
            {
                string line;
                int lineNumber = 1;

                // Write the table header for AnalysisFile
                swAnalysis.WriteLine(new string('-', 50));
                swAnalysis.WriteLine("{0,-10}  {1,-40}", "Line No.", "Moved Word(s)");
                swAnalysis.WriteLine(new string('-', 50));

                // Process each line
                while ((line = sr.ReadLine()) != null)
                {
                    StringBuilder sb = new StringBuilder();
                    StringBuilder evenwords = new StringBuilder();

                    // Analyze the line for even
                    Analysis(line, sb, evenwords, delimiter);


                    swResult.WriteLine(sb.ToString());

                    // Write the even-length words with line number to the AnalysisFile
                    if (evenwords.Length > 0)  // Only write if there are even-length words
                    {
                        swAnalysis.WriteLine("{0,-10}  {1}", lineNumber, evenwords.ToString());
                    }

                    lineNumber++;  // Increment line number
                }

                swAnalysis.WriteLine(new string('-', 50));
            }
        }
    }
}
using System;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;

namespace Lab4
{
    internal class Program
    {
        const string ReadFilePath = "L3_18T.txt";
        const string ResultFile = "Results.txt";
        const string AnalysisFile = "Analysis.txt";

        static void Main(string[] args)
        {
            string delims = " ,V.;:-_!?[]v()@";
            ProcessResult(ReadFilePath, ResultFile, AnalysisFile, delims);
            Console.WriteLine("Processing complete. Check Results.txt and Analysis.txt for output.");
        }

        /// <summary>
        /// Separates the words in the specified line into odd- and even-length groups, appending odd-length words to one
        /// StringBuilder and even-length words to another, then concatenates the even-length words to the end of the
        /// odd-length words.
        /// </summary>
        /// <param name="line">The input string to analyze. Words are separated based on whitespace and common punctuation.</param>
        /// <param name="sb">A StringBuilder to which odd-length words and their delimiters are appended, followed by the even-length
        /// words at the end.</param>
        /// <param name="evenwords">A StringBuilder to which even-length words and their delimiters are appended before being concatenated to the
        /// end of sb.</param>
        static void Analysis(string line, StringBuilder sb, StringBuilder evenwords, string delims)
        {

            string Delims = delims.Replace("-", "\\-").Replace("]", "\\]").Replace("[", "\\[");
            string pattern = $@"([^{Regex.Escape(Delims)}\s]+)([{Regex.Escape(Delims)}]*)";


            MatchCollection matches = Regex.Matches(line, pattern);

            foreach (Match match in matches)
            {
                string word = match.Groups[1].Value;
                string delimiter = match.Groups[2].Value;

                if (word.Length % 2 == 0)
                    evenwords.Append(word + delimiter);
                else
                    sb.Append(word + delimiter);
            }

            sb.Append(evenwords); // moves even-lettered words to the end
        }

        /// <summary>
        /// Processes the contents of a text file, writing odd-length words to a result file and even-length words with
        /// line numbers to an analysis file.
        /// </summary>
        /// <param name="ReadFilePath">The path to the input text file to be read. The file must exist and be encoded in UTF-8.</param>
        /// <param name="ResultFile">The path to the file where odd-length words will be appended. If the file does not exist, it will be
        /// created.</param>
        /// <param name="AnalysisFile">The path to the file where even-length words, along with their corresponding line numbers, will be written.
        /// This file will be overwritten if it already exists.</param>
        static void ProcessResult(string ReadFilePath, string ResultFile, string AnalysisFile, string delimiter)
        {
            using (StreamReader sr = new StreamReader(ReadFilePath, Encoding.UTF8))
            using (StreamWriter swResult = new StreamWriter(ResultFile, false, Encoding.UTF8))  // Append to ResultFile
            using (StreamWriter swAnalysis = new StreamWriter(AnalysisFile, false, Encoding.UTF8))  // Overwrite AnalysisFile
            {
                string line;
                int lineNumber = 1;

                // Write the table header for AnalysisFile
                swAnalysis.WriteLine(new string('-', 50));
                swAnalysis.WriteLine("{0,-10}  {1,-40}", "Line No.", "Moved Word(s)");
                swAnalysis.WriteLine(new string('-', 50));

                // Process each line
                while ((line = sr.ReadLine()) != null)
                {
                    StringBuilder sb = new StringBuilder();
                    StringBuilder evenwords = new StringBuilder();

                    // Analyze the line for even
                    Analysis(line, sb, evenwords, delimiter);


                    swResult.WriteLine(sb.ToString());

                    // Write the even-length words with line number to the AnalysisFile
                    if (evenwords.Length > 0)  // Only write if there are even-length words
                    {
                        swAnalysis.WriteLine("{0,-10}  {1}", lineNumber, evenwords.ToString());
                    }

                    lineNumber++;  // Increment line number
                }

                swAnalysis.WriteLine(new string('-', 50));
            }
        }
    }
}
