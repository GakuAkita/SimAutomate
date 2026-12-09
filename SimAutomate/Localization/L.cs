using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Threading;

namespace SimAutomate.Localization
{
    /// <summary>
    /// Access to the translated strings in Localization\Strings.resx (English, default)
    /// and Localization\Strings.ja.resx (Japanese).
    /// To add a language, add Strings.xx.resx and list "xx" in <see cref="Languages"/>.
    /// </summary>
    public static class L
    {
        private static readonly ResourceManager Rm =
            new ResourceManager("SimAutomate.Localization.Strings", typeof(L).Assembly);

        /// <summary>Supported languages: culture code and the name shown in the Language menu (in its own language).</summary>
        public static readonly Tuple<string, string>[] Languages =
        {
            Tuple.Create("en", "English"),
            Tuple.Create("ja", "日本語"),
        };

        private static CultureInfo _culture = CultureInfo.GetCultureInfo("en");

        /// <summary>Current UI language. Read from any thread (the flow runner uses it too).</summary>
        public static CultureInfo Culture { get { return _culture; } }

        public static string Code { get { return _culture.TwoLetterISOLanguageName; } }

        public static event EventHandler LanguageChanged;

        /// <summary>Language to use when the user has not chosen one: Japanese on Japanese Windows, otherwise English.</summary>
        public static string DefaultCode()
        {
            string os = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return Languages.Any(l => l.Item1 == os) ? os : "en";
        }

        /// <summary>Switches the UI language (English if the code is not supported) and raises LanguageChanged.</summary>
        public static void SetLanguage(string code)
        {
            if (!Languages.Any(l => l.Item1 == code)) code = "en";
            _culture = CultureInfo.GetCultureInfo(code);
            Thread.CurrentThread.CurrentUICulture = _culture;
            var h = LanguageChanged;
            if (h != null) h(null, EventArgs.Empty);
        }

        /// <summary>Translated text for a key; the key itself if it is missing.</summary>
        public static string T(string key)
        {
            return Rm.GetString(key, _culture) ?? key;
        }

        /// <summary>Translated text, or null if the key does not exist.</summary>
        public static string Find(string key)
        {
            return Rm.GetString(key, _culture);
        }

        /// <summary>Translated format string filled with arguments.</summary>
        public static string F(string key, params object[] args)
        {
            return string.Format(_culture, T(key), args);
        }
    }

    /// <summary>
    /// Gives the PropertyGrid translated category / name / description for every step property,
    /// looked up live so switching language updates the grid immediately.
    /// Keys: Cat_General (properties of the Step base class) or Step_[Type] (the others),
    ///       Prop_[Type]_[Property] or Prop_[Property] for the name,
    ///       Desc_[Type]_[Property] or Desc_[Property] for the description.
    /// </summary>
    public class LocalizedTypeDescriptionProvider : TypeDescriptionProvider
    {
        private static readonly TypeDescriptionProvider Parent = TypeDescriptor.GetProvider(typeof(object));

        /// <summary>Builds on the standard .NET type descriptions.</summary>
        public LocalizedTypeDescriptionProvider() : base(Parent) { }

        /// <summary>Returns the standard description of the type with translated properties.</summary>
        public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
        {
            return new Descriptor(base.GetTypeDescriptor(objectType, instance), objectType);
        }

        private sealed class Descriptor : CustomTypeDescriptor
        {
            private readonly Type _type;
            /// <summary>Wraps the standard descriptor of the given step type.</summary>
            public Descriptor(ICustomTypeDescriptor parent, Type type) : base(parent) { _type = type; }

            /// <summary>All properties, with translated texts.</summary>
            public override PropertyDescriptorCollection GetProperties() { return Wrap(base.GetProperties()); }
            /// <summary>Properties matching the attribute filter, with translated texts.</summary>
            public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) { return Wrap(base.GetProperties(attributes)); }

            /// <summary>Wraps each property in a LocalizedProperty.</summary>
            private PropertyDescriptorCollection Wrap(PropertyDescriptorCollection props)
            {
                return new PropertyDescriptorCollection(props.Cast<PropertyDescriptor>()
                    .Select(p => (PropertyDescriptor)new LocalizedProperty(p, _type)).ToArray(), true);
            }
        }

        private sealed class LocalizedProperty : PropertyDescriptor
        {
            private readonly PropertyDescriptor _inner;
            private readonly Type _type;

            /// <summary>Wraps a property; the step type is used to look up its translations.</summary>
            public LocalizedProperty(PropertyDescriptor inner, Type type) : base(inner) { _inner = inner; _type = type; }

            private bool FromBase { get { return _inner.ComponentType == typeof(Model.Step); } }

            public override string Category { get { return L.T(FromBase ? "Cat_General" : "Step_" + _type.Name); } }
            public override string DisplayName
            {
                get { return L.Find("Prop_" + _type.Name + "_" + Name) ?? L.Find("Prop_" + Name) ?? Name; }
            }
            public override string Description
            {
                get { return L.Find("Desc_" + _type.Name + "_" + Name) ?? L.Find("Desc_" + Name) ?? ""; }
            }

            public override Type ComponentType { get { return _inner.ComponentType; } }
            public override bool IsReadOnly { get { return _inner.IsReadOnly; } }
            public override Type PropertyType { get { return _inner.PropertyType; } }
            /// <summary>Passed on to the original property.</summary>
            public override bool CanResetValue(object component) { return _inner.CanResetValue(component); }
            /// <summary>Passed on to the original property.</summary>
            public override object GetValue(object component) { return _inner.GetValue(component); }
            /// <summary>Passed on to the original property.</summary>
            public override void ResetValue(object component) { _inner.ResetValue(component); }
            /// <summary>Passed on to the original property.</summary>
            public override void SetValue(object component, object value) { _inner.SetValue(component, value); }
            /// <summary>Passed on to the original property.</summary>
            public override bool ShouldSerializeValue(object component) { return _inner.ShouldSerializeValue(component); }
        }
    }
}
