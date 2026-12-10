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
    /// <para>
    /// Localization\Strings.resx（英語、既定）と Localization\Strings.ja.resx（日本語）の
    /// 翻訳済み文字列へのアクセス。
    /// 言語を追加するには Strings.xx.resx を追加し、<see cref="Languages"/> に "xx" を加える。
    /// </para>
    /// </summary>
    public static class L
    {
        private static readonly ResourceManager Rm =
            new ResourceManager("SimAutomate.Localization.Strings", typeof(L).Assembly);

        /// <summary>
        /// Supported languages: culture code and the name shown in the Language menu (in its own language).
        /// <para>対応言語: カルチャコードと、言語メニューに表示する名前（その言語自身での表記）。</para>
        /// </summary>
        public static readonly Tuple<string, string>[] Languages =
        {
            Tuple.Create("en", "English"),
            Tuple.Create("ja", "日本語"),
        };

        private static CultureInfo _culture = CultureInfo.GetCultureInfo("en");

        /// <summary>
        /// Current UI language. Read from any thread (the flow runner uses it too).
        /// <para>現在の UI 言語。どのスレッドからでも読める（フローの実行処理も使う）。</para>
        /// </summary>
        public static CultureInfo Culture { get { return _culture; } }

        public static string Code { get { return _culture.TwoLetterISOLanguageName; } }

        public static event EventHandler LanguageChanged;

        /// <summary>
        /// Language to use when the user has not chosen one: Japanese on Japanese Windows, otherwise English.
        /// <para>ユーザーが言語を選んでいないときの言語: 日本語版 Windows では日本語、それ以外は英語。</para>
        /// </summary>
        public static string DefaultCode()
        {
            string os = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            return Languages.Any(l => l.Item1 == os) ? os : "en";
        }

        /// <summary>
        /// Switches the UI language (English if the code is not supported) and raises LanguageChanged.
        /// <para>UI 言語を切り替え（対応していないコードなら英語）、LanguageChanged を発生させる。</para>
        /// </summary>
        public static void SetLanguage(string code)
        {
            if (!Languages.Any(l => l.Item1 == code)) code = "en";
            _culture = CultureInfo.GetCultureInfo(code);
            Thread.CurrentThread.CurrentUICulture = _culture;
            var h = LanguageChanged;
            if (h != null) h(null, EventArgs.Empty);
        }

        /// <summary>
        /// Translated text for a key; the key itself if it is missing.
        /// <para>キーに対する翻訳済みの文字列。見つからなければキーそのもの。</para>
        /// </summary>
        public static string T(string key)
        {
            return Rm.GetString(key, _culture) ?? key;
        }

        /// <summary>
        /// Translated text, or null if the key does not exist.
        /// <para>翻訳済みの文字列。キーが存在しなければ null。</para>
        /// </summary>
        public static string Find(string key)
        {
            return Rm.GetString(key, _culture);
        }

        /// <summary>
        /// Translated format string filled with arguments.
        /// <para>引数を埋め込んだ翻訳済みの書式文字列。</para>
        /// </summary>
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
    /// <para>
    /// PropertyGrid に、各ステップのプロパティの翻訳済みのカテゴリ / 名前 / 説明を渡す。
    /// その都度参照するので、言語を切り替えるとすぐにグリッドに反映される。
    /// キー: Cat_General（Step 基底クラスのプロパティ）または Step_[Type]（それ以外）、
    ///       名前は Prop_[Type]_[Property] または Prop_[Property]、
    ///       説明は Desc_[Type]_[Property] または Desc_[Property]。
    /// </para>
    /// </summary>
    public class LocalizedTypeDescriptionProvider : TypeDescriptionProvider
    {
        private static readonly TypeDescriptionProvider Parent = TypeDescriptor.GetProvider(typeof(object));

        /// <summary>
        /// Builds on the standard .NET type descriptions.
        /// <para>標準の .NET の型情報をもとにする。</para>
        /// </summary>
        public LocalizedTypeDescriptionProvider() : base(Parent) { }

        /// <summary>
        /// Returns the standard description of the type with translated properties.
        /// <para>プロパティを翻訳した、型の標準の型情報を返す。</para>
        /// </summary>
        public override ICustomTypeDescriptor GetTypeDescriptor(Type objectType, object instance)
        {
            return new Descriptor(base.GetTypeDescriptor(objectType, instance), objectType);
        }

        private sealed class Descriptor : CustomTypeDescriptor
        {
            private readonly Type _type;
            /// <summary>
            /// Wraps the standard descriptor of the given step type.
            /// <para>指定されたステップ型の標準の記述子を包む。</para>
            /// </summary>
            public Descriptor(ICustomTypeDescriptor parent, Type type) : base(parent) { _type = type; }

            /// <summary>
            /// All properties, with translated texts.
            /// <para>翻訳済みの文字列を持つ、すべてのプロパティ。</para>
            /// </summary>
            public override PropertyDescriptorCollection GetProperties() { return Wrap(base.GetProperties()); }
            /// <summary>
            /// Properties matching the attribute filter, with translated texts.
            /// <para>属性フィルターに一致する、翻訳済みの文字列を持つプロパティ。</para>
            /// </summary>
            public override PropertyDescriptorCollection GetProperties(Attribute[] attributes) { return Wrap(base.GetProperties(attributes)); }

            /// <summary>
            /// Wraps each property in a LocalizedProperty.
            /// <para>各プロパティを LocalizedProperty で包む。</para>
            /// </summary>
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

            /// <summary>
            /// Wraps a property; the step type is used to look up its translations.
            /// <para>プロパティを包む。翻訳の参照にはステップ型を使う。</para>
            /// </summary>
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
            /// <summary>
            /// Passed on to the original property.
            /// <para>元のプロパティにそのまま渡す。</para>
            /// </summary>
            public override bool CanResetValue(object component) { return _inner.CanResetValue(component); }
            /// <summary>
            /// Passed on to the original property.
            /// <para>元のプロパティにそのまま渡す。</para>
            /// </summary>
            public override object GetValue(object component) { return _inner.GetValue(component); }
            /// <summary>
            /// Passed on to the original property.
            /// <para>元のプロパティにそのまま渡す。</para>
            /// </summary>
            public override void ResetValue(object component) { _inner.ResetValue(component); }
            /// <summary>
            /// Passed on to the original property.
            /// <para>元のプロパティにそのまま渡す。</para>
            /// </summary>
            public override void SetValue(object component, object value) { _inner.SetValue(component, value); }
            /// <summary>
            /// Passed on to the original property.
            /// <para>元のプロパティにそのまま渡す。</para>
            /// </summary>
            public override bool ShouldSerializeValue(object component) { return _inner.ShouldSerializeValue(component); }
        }
    }
}
