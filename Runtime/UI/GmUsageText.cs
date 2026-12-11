using System;
using System.Text;
using UnityEngine;

namespace UniGM
{
    /// <summary>
    /// 把命令用法画成接近终端的样子：命令名黄色，-选项更淡，# 注释保持灰色。
    /// </summary>
    internal static class GmUsageText
    {
        internal static readonly Color Name = new Color(0.490f, 0.690f, 0.910f, 1f);

        private const string NameColor = "#7DB0E8";
        private const string OptionColor = "#7A7A74";
        private const string CommentColor = "#C8C8C8";
        private static readonly StringBuilder Buffer = new StringBuilder(128);

        public static string PresentEcho(string commandLine)
        {
            if (string.IsNullOrEmpty(commandLine))
                return "PS";

            int nameLength = 0;
            while (nameLength < commandLine.Length
                   && commandLine[nameLength] != ' '
                   && commandLine[nameLength] != '\t')
                nameLength++;

            Buffer.Clear();
            Buffer.Append("PS > ");
            AppendSyntax(Buffer, commandLine, 0, commandLine.Length, commandLine.Substring(0, nameLength));
            return Buffer.ToString();
        }

        public static string Present(string line, string commandName)
        {
            if (string.IsNullOrEmpty(line))
                return string.Empty;

            int hash = line.IndexOf('#');
            int syntaxLength = hash < 0 ? line.Length : hash;
            Buffer.Clear();
            AppendSyntax(Buffer, line, 0, syntaxLength, commandName);
            while (Buffer.Length > 0 && Buffer[Buffer.Length - 1] == ' ')
                Buffer.Length--;

            if (hash < 0)
                return Buffer.ToString();

            Buffer.Append("  <color=");
            Buffer.Append(CommentColor);
            Buffer.Append('>');
            int comment = hash;
            while (comment < line.Length && line[comment] == ' ')
                comment++;
            Buffer.Append(line, comment, line.Length - comment);
            Buffer.Append("</color>");
            return Buffer.ToString();
        }

        private static void AppendSyntax(StringBuilder builder, string line, int start, int end, string commandName)
        {
            int index = start;
            while (index < end)
            {
                char current = line[index];
                if (current == ' ' || current == '\t')
                {
                    builder.Append(current);
                    index++;
                    continue;
                }

                int tokenStart = index;
                while (index < end && line[index] != ' ' && line[index] != '\t')
                    index++;

                string token = line.Substring(tokenStart, index - tokenStart);
                if (IsCommandName(token, commandName))
                    AppendColored(builder, token, NameColor);
                else if (IsOption(token))
                    AppendColored(builder, token, OptionColor);
                else
                    builder.Append(token);
            }
        }

        private static void AppendColored(StringBuilder builder, string token, string color)
        {
            builder.Append("<color=");
            builder.Append(color);
            builder.Append('>');
            builder.Append(token);
            builder.Append("</color>");
        }

        private static bool IsCommandName(string token, string commandName)
        {
            return !string.IsNullOrEmpty(commandName)
                   && string.Equals(token, commandName, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsOption(string token)
        {
            if (token.Length < 2 || token[0] != '-')
                return false;

            char second = token[1];
            if (second == '-')
                return token.Length > 2;

            return (second >= 'A' && second <= 'Z') || (second >= 'a' && second <= 'z');
        }
    }
}
