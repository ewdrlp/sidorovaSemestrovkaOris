using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;

namespace DarkTalesWebServer.Services
{
    public class TemplateEngine
    {
        public string Render(string templatePath, Dictionary<string, string> commonData, Dictionary<string, List<Dictionary<string, string>>> listData)
        {
            if (!File.Exists(templatePath)) return $"Файл {templatePath} не найден";

            string html = File.ReadAllText(templatePath);

            var loopRegex = new Regex(@"\{\{#each\s+(?<listName>\w+)\}\}(?<content>.*?)\{\{/each\}\}", RegexOptions.Singleline);

            html = loopRegex.Replace(html, match =>
            {
                string listName = match.Groups["listName"].Value;
                string content = match.Groups["content"].Value;
                string resultHtml = "";

                if (listData != null && listData.ContainsKey(listName))
                {
                    foreach (var itemData in listData[listName])
                    {
                        string itemHtml = content;
                        foreach (var field in itemData)
                        {
                            itemHtml = Regex.Replace(itemHtml, @"\{\{\s*" + field.Key + @"\s*\}\}", field.Value ?? "");
                        }
                        resultHtml += itemHtml;
                    }
                }
                return resultHtml;
            });

            if (commonData != null)
            {
                foreach (var item in commonData)
                {
                    html = Regex.Replace(html, @"\{\{\s*" + item.Key + @"\s*\}\}", item.Value ?? "");
                }
            }

            return html;
        }

        public string RenderList(string templatePath, Dictionary<string, string> commonData, List<Dictionary<string, string>> listItems, string listPlaceholder)
        {
            var listData = new Dictionary<string, List<Dictionary<string, string>>>
            {
                { listPlaceholder, listItems }
            };
            return Render(templatePath, commonData, listData);
        }
    }
}