
using Microsoft.AspNetCore.Razor.TagHelpers;

public class MarkdownTagHelper : TagHelper
{
    public override async Task ProcessAsync(
    TagHelperContext context, TagHelperOutput output)
    {
        TagHelperContent markdownRazorContent = await
        output.GetChildContentAsync(NullHtmlEncoder.Default);
        string markdown =
        markdownRazorContent.GetContent(NullHtmlEncoder.Default);
        string html = Markdig.Markdown.ToHtml(markdown);
        output.Content.SetHtmlContent(html);
        output.TagName = null;
    }
}
