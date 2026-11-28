using System;
using System.Windows.Markup;

namespace VetClinic.Localization
{
    /// <summary>
    /// XAML markup extension for localized text:
    /// <c>Text="{loc:Loc Tab_Clients}"</c> takes the string "Tab_Clients" from the resources.
    /// </summary>
    [MarkupExtensionReturnType(typeof(string))]
    public class LocExtension : MarkupExtension
    {
        public LocExtension() { }

        public LocExtension(string key)
        {
            Key = key;
        }

        [ConstructorArgument("key")]
        public string Key { get; set; }

        public override object ProvideValue(IServiceProvider serviceProvider) => Loc.Get(Key);
    }
}
