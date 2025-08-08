using System;
using System.IO;
using System.Reflection;
using PdfSharp.Fonts;

namespace shoplo
{
    public class CustomFontResolver : IFontResolver
    {
        public static readonly CustomFontResolver Instance = new CustomFontResolver();

        public FontResolverInfo ResolveTypeface(string familyName, bool isBold, bool isItalic)
        {
            if (familyName.Equals("Arial", StringComparison.OrdinalIgnoreCase))
            {
                if (isBold && isItalic)
                    return new FontResolverInfo("Arial-BoldItalic");
                if (isBold)
                    return new FontResolverInfo("Arial-Bold");
                if (isItalic)
                    return new FontResolverInfo("Arial-Italic");
                return new FontResolverInfo("Arial-Regular");
            }

            return null; // fallback
        }

        public byte[] GetFont(string faceName)
        {
            switch (faceName)
            {
                case "Arial-Regular":
                    return File.ReadAllBytes("arial.ttf");
                case "Arial-Bold":
                    return File.ReadAllBytes("arialbd.ttf");
                case "Arial-Italic":
                    return File.ReadAllBytes("ariali.ttf");
                case "Arial-BoldItalic":
                    return File.ReadAllBytes("arialbi.ttf");
                default:
                    throw new InvalidOperationException("Font not found: " + faceName);
            }
        }
    }
}
