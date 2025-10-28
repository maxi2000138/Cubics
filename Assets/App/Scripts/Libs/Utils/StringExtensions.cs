using UnityEngine;

namespace App.Scripts.Libs.Utils
{
  public static class StringExtensions
  {
      public static bool IsNullOrEmpty(this string str) => 
          string.IsNullOrWhiteSpace(str);
        
        public static string WithColorTag(this string text, Color color)
        {
            var hexColor = ColorUtility.ToHtmlStringRGB(color);
            return WithColorTag(text, hexColor);
        }
        
        public static string WithColorTag(this string text, string hexColor) => 
            $"<color=#{hexColor}>{text}</color>";
      
  }
}