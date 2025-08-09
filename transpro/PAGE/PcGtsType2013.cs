using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro.PAGE.PAGE2013
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    [System.Xml.Serialization.XmlRootAttribute("PcGts", Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15", IsNullable = false)]
    public partial class PcGtsType
    {

        private MetadataType metadataField;

        private PageType pageField;

        private string pcGtsIdField;

        /// <remarks/>
        public MetadataType Metadata
        {
            get
            {
                return this.metadataField;
            }
            set
            {
                this.metadataField = value;
            }
        }

        /// <remarks/>
        public PageType Page
        {
            get
            {
                return this.pageField;
            }
            set
            {
                this.pageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string pcGtsId
        {
            get
            {
                return this.pcGtsIdField;
            }
            set
            {
                this.pcGtsIdField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class MetadataType
    {

        private string creatorField;

        private System.DateTime createdField;

        private System.DateTime lastChangeField;

        private string commentsField;

        /// <remarks/>
        public string Creator
        {
            get
            {
                return this.creatorField;
            }
            set
            {
                this.creatorField = value;
            }
        }

        /// <remarks/>
        public System.DateTime Created
        {
            get
            {
                return this.createdField;
            }
            set
            {
                this.createdField = value;
            }
        }

        /// <remarks/>
        public System.DateTime LastChange
        {
            get
            {
                return this.lastChangeField;
            }
            set
            {
                this.lastChangeField = value;
            }
        }

        /// <remarks/>
        public string Comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class TextStyleType
    {

        private string fontFamilyField;

        private bool serifField;

        private bool serifFieldSpecified;

        private bool monospaceField;

        private bool monospaceFieldSpecified;

        private float fontSizeField;

        private bool fontSizeFieldSpecified;

        private int kerningField;

        private bool kerningFieldSpecified;

        private ColourSimpleType textColourField;

        private bool textColourFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool reverseVideoField;

        private bool reverseVideoFieldSpecified;

        private bool boldField;

        private bool boldFieldSpecified;

        private bool italicField;

        private bool italicFieldSpecified;

        private bool underlinedField;

        private bool underlinedFieldSpecified;

        private bool subscriptField;

        private bool subscriptFieldSpecified;

        private bool superscriptField;

        private bool superscriptFieldSpecified;

        private bool strikethroughField;

        private bool strikethroughFieldSpecified;

        private bool smallCapsField;

        private bool smallCapsFieldSpecified;

        private bool letterSpacedField;

        private bool letterSpacedFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string fontFamily
        {
            get
            {
                return this.fontFamilyField;
            }
            set
            {
                this.fontFamilyField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool serif
        {
            get
            {
                return this.serifField;
            }
            set
            {
                this.serifField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool serifSpecified
        {
            get
            {
                return this.serifFieldSpecified;
            }
            set
            {
                this.serifFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool monospace
        {
            get
            {
                return this.monospaceField;
            }
            set
            {
                this.monospaceField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool monospaceSpecified
        {
            get
            {
                return this.monospaceFieldSpecified;
            }
            set
            {
                this.monospaceFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float fontSize
        {
            get
            {
                return this.fontSizeField;
            }
            set
            {
                this.fontSizeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool fontSizeSpecified
        {
            get
            {
                return this.fontSizeFieldSpecified;
            }
            set
            {
                this.fontSizeFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int kerning
        {
            get
            {
                return this.kerningField;
            }
            set
            {
                this.kerningField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool kerningSpecified
        {
            get
            {
                return this.kerningFieldSpecified;
            }
            set
            {
                this.kerningFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType textColour
        {
            get
            {
                return this.textColourField;
            }
            set
            {
                this.textColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool textColourSpecified
        {
            get
            {
                return this.textColourFieldSpecified;
            }
            set
            {
                this.textColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool reverseVideo
        {
            get
            {
                return this.reverseVideoField;
            }
            set
            {
                this.reverseVideoField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool reverseVideoSpecified
        {
            get
            {
                return this.reverseVideoFieldSpecified;
            }
            set
            {
                this.reverseVideoFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool bold
        {
            get
            {
                return this.boldField;
            }
            set
            {
                this.boldField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool boldSpecified
        {
            get
            {
                return this.boldFieldSpecified;
            }
            set
            {
                this.boldFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool italic
        {
            get
            {
                return this.italicField;
            }
            set
            {
                this.italicField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool italicSpecified
        {
            get
            {
                return this.italicFieldSpecified;
            }
            set
            {
                this.italicFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool underlined
        {
            get
            {
                return this.underlinedField;
            }
            set
            {
                this.underlinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool underlinedSpecified
        {
            get
            {
                return this.underlinedFieldSpecified;
            }
            set
            {
                this.underlinedFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool subscript
        {
            get
            {
                return this.subscriptField;
            }
            set
            {
                this.subscriptField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool subscriptSpecified
        {
            get
            {
                return this.subscriptFieldSpecified;
            }
            set
            {
                this.subscriptFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool superscript
        {
            get
            {
                return this.superscriptField;
            }
            set
            {
                this.superscriptField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool superscriptSpecified
        {
            get
            {
                return this.superscriptFieldSpecified;
            }
            set
            {
                this.superscriptFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool strikethrough
        {
            get
            {
                return this.strikethroughField;
            }
            set
            {
                this.strikethroughField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool strikethroughSpecified
        {
            get
            {
                return this.strikethroughFieldSpecified;
            }
            set
            {
                this.strikethroughFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool smallCaps
        {
            get
            {
                return this.smallCapsField;
            }
            set
            {
                this.smallCapsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool smallCapsSpecified
        {
            get
            {
                return this.smallCapsFieldSpecified;
            }
            set
            {
                this.smallCapsFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool letterSpaced
        {
            get
            {
                return this.letterSpacedField;
            }
            set
            {
                this.letterSpacedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool letterSpacedSpecified
        {
            get
            {
                return this.letterSpacedFieldSpecified;
            }
            set
            {
                this.letterSpacedFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum ColourSimpleType
    {

        /// <remarks/>
        black,

        /// <remarks/>
        blue,

        /// <remarks/>
        brown,

        /// <remarks/>
        cyan,

        /// <remarks/>
        green,

        /// <remarks/>
        grey,

        /// <remarks/>
        indigo,

        /// <remarks/>
        magenta,

        /// <remarks/>
        orange,

        /// <remarks/>
        pink,

        /// <remarks/>
        red,

        /// <remarks/>
        turquoise,

        /// <remarks/>
        violet,

        /// <remarks/>
        white,

        /// <remarks/>
        yellow,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class TextEquivType
    {

        private string plainTextField;

        private string unicodeField;

        private float confField;

        private bool confFieldSpecified;

        /// <remarks/>
        public string PlainText
        {
            get
            {
                return this.plainTextField;
            }
            set
            {
                this.plainTextField = value;
            }
        }

        /// <remarks/>
        public string Unicode
        {
            get
            {
                return this.unicodeField;
            }
            set
            {
                this.unicodeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float conf
        {
            get
            {
                return this.confField;
            }
            set
            {
                this.confField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool confSpecified
        {
            get
            {
                return this.confFieldSpecified;
            }
            set
            {
                this.confFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class GlyphType
    {

        private CoordsType coordsField;

        private TextEquivType textEquivField;

        private TextStyleType textStyleField;

        private string idField;

        private bool ligatureField;

        private bool ligatureFieldSpecified;

        private bool symbolField;

        private bool symbolFieldSpecified;

        private ProductionSimpleType productionField;

        private bool productionFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        public CoordsType Coords
        {
            get
            {
                return this.coordsField;
            }
            set
            {
                this.coordsField = value;
            }
        }

        /// <remarks/>
        public TextEquivType TextEquiv
        {
            get
            {
                return this.textEquivField;
            }
            set
            {
                this.textEquivField = value;
            }
        }

        /// <remarks/>
        public TextStyleType TextStyle
        {
            get
            {
                return this.textStyleField;
            }
            set
            {
                this.textStyleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool ligature
        {
            get
            {
                return this.ligatureField;
            }
            set
            {
                this.ligatureField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool ligatureSpecified
        {
            get
            {
                return this.ligatureFieldSpecified;
            }
            set
            {
                this.ligatureFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool symbol
        {
            get
            {
                return this.symbolField;
            }
            set
            {
                this.symbolField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool symbolSpecified
        {
            get
            {
                return this.symbolFieldSpecified;
            }
            set
            {
                this.symbolFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ProductionSimpleType production
        {
            get
            {
                return this.productionField;
            }
            set
            {
                this.productionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool productionSpecified
        {
            get
            {
                return this.productionFieldSpecified;
            }
            set
            {
                this.productionFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string custom
        {
            get
            {
                return this.customField;
            }
            set
            {
                this.customField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class CoordsType
    {

        private string pointsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string points
        {
            get
            {
                return this.pointsField;
            }
            set
            {
                this.pointsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum ProductionSimpleType
    {

        /// <remarks/>
        printed,

        /// <remarks/>
        typewritten,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("handwritten-cursive")]
        handwrittencursive,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("handwritten-printscript")]
        handwrittenprintscript,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("medieval-manuscript")]
        medievalmanuscript,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class WordType
    {

        private CoordsType coordsField;

        private GlyphType[] glyphField;

        private TextEquivType textEquivField;

        private TextStyleType textStyleField;

        private string idField;

        private LanguageSimpleType languageField;

        private bool languageFieldSpecified;

        private ProductionSimpleType productionField;

        private bool productionFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        public CoordsType Coords
        {
            get
            {
                return this.coordsField;
            }
            set
            {
                this.coordsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Glyph")]
        public GlyphType[] Glyph
        {
            get
            {
                return this.glyphField;
            }
            set
            {
                this.glyphField = value;
            }
        }

        /// <remarks/>
        public TextEquivType TextEquiv
        {
            get
            {
                return this.textEquivField;
            }
            set
            {
                this.textEquivField = value;
            }
        }

        /// <remarks/>
        public TextStyleType TextStyle
        {
            get
            {
                return this.textStyleField;
            }
            set
            {
                this.textStyleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public LanguageSimpleType language
        {
            get
            {
                return this.languageField;
            }
            set
            {
                this.languageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool languageSpecified
        {
            get
            {
                return this.languageFieldSpecified;
            }
            set
            {
                this.languageFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ProductionSimpleType production
        {
            get
            {
                return this.productionField;
            }
            set
            {
                this.productionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool productionSpecified
        {
            get
            {
                return this.productionFieldSpecified;
            }
            set
            {
                this.productionFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string custom
        {
            get
            {
                return this.customField;
            }
            set
            {
                this.customField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum LanguageSimpleType
    {

        /// <remarks/>
        Abkhaz,

        /// <remarks/>
        Afar,

        /// <remarks/>
        Afrikaans,

        /// <remarks/>
        Akan,

        /// <remarks/>
        Albanian,

        /// <remarks/>
        Amharic,

        /// <remarks/>
        Arabic,

        /// <remarks/>
        Aragonese,

        /// <remarks/>
        Armenian,

        /// <remarks/>
        Assamese,

        /// <remarks/>
        Avaric,

        /// <remarks/>
        Avestan,

        /// <remarks/>
        Aymara,

        /// <remarks/>
        Azerbaijani,

        /// <remarks/>
        Bambara,

        /// <remarks/>
        Bashkir,

        /// <remarks/>
        Basque,

        /// <remarks/>
        Belarusian,

        /// <remarks/>
        Bengali,

        /// <remarks/>
        Bihari,

        /// <remarks/>
        Bislama,

        /// <remarks/>
        Bosnian,

        /// <remarks/>
        Breton,

        /// <remarks/>
        Bulgarian,

        /// <remarks/>
        Burmese,

        /// <remarks/>
        Cambodian,

        /// <remarks/>
        Cantonese,

        /// <remarks/>
        Catalan,

        /// <remarks/>
        Chamorro,

        /// <remarks/>
        Chechen,

        /// <remarks/>
        Chichewa,

        /// <remarks/>
        Chinese,

        /// <remarks/>
        Chuvash,

        /// <remarks/>
        Cornish,

        /// <remarks/>
        Corsican,

        /// <remarks/>
        Cree,

        /// <remarks/>
        Croatian,

        /// <remarks/>
        Czech,

        /// <remarks/>
        Danish,

        /// <remarks/>
        Divehi,

        /// <remarks/>
        Dutch,

        /// <remarks/>
        Dzongkha,

        /// <remarks/>
        English,

        /// <remarks/>
        Esperanto,

        /// <remarks/>
        Estonian,

        /// <remarks/>
        Ewe,

        /// <remarks/>
        Faroese,

        /// <remarks/>
        Fijian,

        /// <remarks/>
        Finnish,

        /// <remarks/>
        French,

        /// <remarks/>
        Fula,

        /// <remarks/>
        Gaelic,

        /// <remarks/>
        Galician,

        /// <remarks/>
        Ganda,

        /// <remarks/>
        Georgian,

        /// <remarks/>
        German,

        /// <remarks/>
        Greek,

        /// <remarks/>
        Guaraní,

        /// <remarks/>
        Gujarati,

        /// <remarks/>
        Haitian,

        /// <remarks/>
        Hausa,

        /// <remarks/>
        Hebrew,

        /// <remarks/>
        Herero,

        /// <remarks/>
        Hindi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hiri Motu")]
        HiriMotu,

        /// <remarks/>
        Hungarian,

        /// <remarks/>
        Icelandic,

        /// <remarks/>
        Ido,

        /// <remarks/>
        Igbo,

        /// <remarks/>
        Indonesian,

        /// <remarks/>
        Interlingua,

        /// <remarks/>
        Interlingue,

        /// <remarks/>
        Inuktitut,

        /// <remarks/>
        Inupiaq,

        /// <remarks/>
        Irish,

        /// <remarks/>
        Italian,

        /// <remarks/>
        Japanese,

        /// <remarks/>
        Javanese,

        /// <remarks/>
        Kalaallisut,

        /// <remarks/>
        Kannada,

        /// <remarks/>
        Kanuri,

        /// <remarks/>
        Kashmiri,

        /// <remarks/>
        Kazakh,

        /// <remarks/>
        Khmer,

        /// <remarks/>
        Kikuyu,

        /// <remarks/>
        Kinyarwanda,

        /// <remarks/>
        Kirundi,

        /// <remarks/>
        Komi,

        /// <remarks/>
        Kongo,

        /// <remarks/>
        Korean,

        /// <remarks/>
        Kurdish,

        /// <remarks/>
        Kwanyama,

        /// <remarks/>
        Kyrgyz,

        /// <remarks/>
        Lao,

        /// <remarks/>
        Latin,

        /// <remarks/>
        Latvian,

        /// <remarks/>
        Limburgish,

        /// <remarks/>
        Lingala,

        /// <remarks/>
        Lithuanian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Luba-Katanga")]
        LubaKatanga,

        /// <remarks/>
        Luxembourgish,

        /// <remarks/>
        Macedonian,

        /// <remarks/>
        Malagasy,

        /// <remarks/>
        Malay,

        /// <remarks/>
        Malayalam,

        /// <remarks/>
        Maltese,

        /// <remarks/>
        Manx,

        /// <remarks/>
        Māori,

        /// <remarks/>
        Marathi,

        /// <remarks/>
        Marshallese,

        /// <remarks/>
        Mongolian,

        /// <remarks/>
        Nauru,

        /// <remarks/>
        Navajo,

        /// <remarks/>
        Ndonga,

        /// <remarks/>
        Nepali,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("North Ndebele")]
        NorthNdebele,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Northern Sami")]
        NorthernSami,

        /// <remarks/>
        Norwegian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Norwegian Bokmål")]
        NorwegianBokmål,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Norwegian Nynorsk")]
        NorwegianNynorsk,

        /// <remarks/>
        Nuosu,

        /// <remarks/>
        Occitan,

        /// <remarks/>
        Ojibwe,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Old Church Slavonic")]
        OldChurchSlavonic,

        /// <remarks/>
        Oriya,

        /// <remarks/>
        Oromo,

        /// <remarks/>
        Ossetian,

        /// <remarks/>
        Pāli,

        /// <remarks/>
        Panjabi,

        /// <remarks/>
        Pashto,

        /// <remarks/>
        Persian,

        /// <remarks/>
        Polish,

        /// <remarks/>
        Portuguese,

        /// <remarks/>
        Punjabi,

        /// <remarks/>
        Quechua,

        /// <remarks/>
        Romanian,

        /// <remarks/>
        Romansh,

        /// <remarks/>
        Russian,

        /// <remarks/>
        Samoan,

        /// <remarks/>
        Sango,

        /// <remarks/>
        Sanskrit,

        /// <remarks/>
        Sardinian,

        /// <remarks/>
        Serbian,

        /// <remarks/>
        Shona,

        /// <remarks/>
        Sindhi,

        /// <remarks/>
        Sinhala,

        /// <remarks/>
        Slovak,

        /// <remarks/>
        Slovene,

        /// <remarks/>
        Somali,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("South Ndebele")]
        SouthNdebele,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Southern Sotho")]
        SouthernSotho,

        /// <remarks/>
        Spanish,

        /// <remarks/>
        Sundanese,

        /// <remarks/>
        Swahili,

        /// <remarks/>
        Swati,

        /// <remarks/>
        Swedish,

        /// <remarks/>
        Tagalog,

        /// <remarks/>
        Tahitian,

        /// <remarks/>
        Tajik,

        /// <remarks/>
        Tamil,

        /// <remarks/>
        Tatar,

        /// <remarks/>
        Telugu,

        /// <remarks/>
        Thai,

        /// <remarks/>
        Tibetan,

        /// <remarks/>
        Tigrinya,

        /// <remarks/>
        Tonga,

        /// <remarks/>
        Tsonga,

        /// <remarks/>
        Tswana,

        /// <remarks/>
        Turkish,

        /// <remarks/>
        Turkmen,

        /// <remarks/>
        Twi,

        /// <remarks/>
        Uighur,

        /// <remarks/>
        Ukrainian,

        /// <remarks/>
        Urdu,

        /// <remarks/>
        Uzbek,

        /// <remarks/>
        Venda,

        /// <remarks/>
        Vietnamese,

        /// <remarks/>
        Volapük,

        /// <remarks/>
        Walloon,

        /// <remarks/>
        Welsh,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Western Frisian")]
        WesternFrisian,

        /// <remarks/>
        Wolof,

        /// <remarks/>
        Xhosa,

        /// <remarks/>
        Yiddish,

        /// <remarks/>
        Yoruba,

        /// <remarks/>
        Zhuang,

        /// <remarks/>
        Zulu,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class BaselineType
    {

        private string pointsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string points
        {
            get
            {
                return this.pointsField;
            }
            set
            {
                this.pointsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class TextLineType
    {

        private CoordsType coordsField;

        private BaselineType baselineField;

        private WordType[] wordField;

        private TextEquivType textEquivField;

        private TextStyleType textStyleField;

        private string idField;

        private LanguageSimpleType primaryLanguageField;

        private bool primaryLanguageFieldSpecified;

        private ProductionSimpleType productionField;

        private bool productionFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        public CoordsType Coords
        {
            get
            {
                return this.coordsField;
            }
            set
            {
                this.coordsField = value;
            }
        }

        /// <remarks/>
        public BaselineType Baseline
        {
            get
            {
                return this.baselineField;
            }
            set
            {
                this.baselineField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Word")]
        public WordType[] Word
        {
            get
            {
                return this.wordField;
            }
            set
            {
                this.wordField = value;
            }
        }

        /// <remarks/>
        public TextEquivType TextEquiv
        {
            get
            {
                return this.textEquivField;
            }
            set
            {
                this.textEquivField = value;
            }
        }

        /// <remarks/>
        public TextStyleType TextStyle
        {
            get
            {
                return this.textStyleField;
            }
            set
            {
                this.textStyleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public LanguageSimpleType primaryLanguage
        {
            get
            {
                return this.primaryLanguageField;
            }
            set
            {
                this.primaryLanguageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool primaryLanguageSpecified
        {
            get
            {
                return this.primaryLanguageFieldSpecified;
            }
            set
            {
                this.primaryLanguageFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ProductionSimpleType production
        {
            get
            {
                return this.productionField;
            }
            set
            {
                this.productionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool productionSpecified
        {
            get
            {
                return this.productionFieldSpecified;
            }
            set
            {
                this.productionFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string custom
        {
            get
            {
                return this.customField;
            }
            set
            {
                this.customField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(UnknownRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(NoiseRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(AdvertRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(MusicRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(ChemRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(MathsRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(SeparatorRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(ChartRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(TableRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(GraphicRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(LineDrawingRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(ImageRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(TextRegionType))]
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public abstract partial class RegionType
    {

        private CoordsType coordsField;

        private RegionType[] itemsField;

        private string idField;

        private string customField;

        private string commentsField;

        /// <remarks/>
        public CoordsType Coords
        {
            get
            {
                return this.coordsField;
            }
            set
            {
                this.coordsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AdvertRegion", typeof(AdvertRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChartRegion", typeof(ChartRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChemRegion", typeof(ChemRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("GraphicRegion", typeof(GraphicRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ImageRegion", typeof(ImageRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("LineDrawingRegion", typeof(LineDrawingRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("MathsRegion", typeof(MathsRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("MusicRegion", typeof(MusicRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("NoiseRegion", typeof(NoiseRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("SeparatorRegion", typeof(SeparatorRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TableRegion", typeof(TableRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TextRegion", typeof(TextRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("UnknownRegion", typeof(UnknownRegionType))]
        public RegionType[] Items
        {
            get
            {
                return this.itemsField;
            }
            set
            {
                this.itemsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string custom
        {
            get
            {
                return this.customField;
            }
            set
            {
                this.customField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class AdvertRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class ChartRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ChartTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private int numColoursField;

        private bool numColoursFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ChartTypeSimpleType type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool typeSpecified
        {
            get
            {
                return this.typeFieldSpecified;
            }
            set
            {
                this.typeFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int numColours
        {
            get
            {
                return this.numColoursField;
            }
            set
            {
                this.numColoursField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool numColoursSpecified
        {
            get
            {
                return this.numColoursFieldSpecified;
            }
            set
            {
                this.numColoursFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool embText
        {
            get
            {
                return this.embTextField;
            }
            set
            {
                this.embTextField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool embTextSpecified
        {
            get
            {
                return this.embTextFieldSpecified;
            }
            set
            {
                this.embTextFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum ChartTypeSimpleType
    {

        /// <remarks/>
        bar,

        /// <remarks/>
        line,

        /// <remarks/>
        pie,

        /// <remarks/>
        scatter,

        /// <remarks/>
        surface,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class ChemRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class GraphicRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private GraphicsTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private int numColoursField;

        private bool numColoursFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public GraphicsTypeSimpleType type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool typeSpecified
        {
            get
            {
                return this.typeFieldSpecified;
            }
            set
            {
                this.typeFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int numColours
        {
            get
            {
                return this.numColoursField;
            }
            set
            {
                this.numColoursField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool numColoursSpecified
        {
            get
            {
                return this.numColoursFieldSpecified;
            }
            set
            {
                this.numColoursFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool embText
        {
            get
            {
                return this.embTextField;
            }
            set
            {
                this.embTextField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool embTextSpecified
        {
            get
            {
                return this.embTextFieldSpecified;
            }
            set
            {
                this.embTextFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum GraphicsTypeSimpleType
    {

        /// <remarks/>
        logo,

        /// <remarks/>
        letterhead,

        /// <remarks/>
        decoration,

        /// <remarks/>
        frame,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("handwritten-annotation")]
        handwrittenannotation,

        /// <remarks/>
        stamp,

        /// <remarks/>
        signature,

        /// <remarks/>
        barcode,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("paper-grow")]
        papergrow,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("punch-hole")]
        punchhole,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class ImageRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourDepthSimpleType colourDepthField;

        private bool colourDepthFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourDepthSimpleType colourDepth
        {
            get
            {
                return this.colourDepthField;
            }
            set
            {
                this.colourDepthField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool colourDepthSpecified
        {
            get
            {
                return this.colourDepthFieldSpecified;
            }
            set
            {
                this.colourDepthFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool embText
        {
            get
            {
                return this.embTextField;
            }
            set
            {
                this.embTextField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool embTextSpecified
        {
            get
            {
                return this.embTextFieldSpecified;
            }
            set
            {
                this.embTextFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum ColourDepthSimpleType
    {

        /// <remarks/>
        bilevel,

        /// <remarks/>
        greyscale,

        /// <remarks/>
        colour,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class LineDrawingRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType penColourField;

        private bool penColourFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType penColour
        {
            get
            {
                return this.penColourField;
            }
            set
            {
                this.penColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool penColourSpecified
        {
            get
            {
                return this.penColourFieldSpecified;
            }
            set
            {
                this.penColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool embText
        {
            get
            {
                return this.embTextField;
            }
            set
            {
                this.embTextField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool embTextSpecified
        {
            get
            {
                return this.embTextFieldSpecified;
            }
            set
            {
                this.embTextFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class MathsRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class MusicRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class NoiseRegionType : RegionType
    {
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class SeparatorRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType colourField;

        private bool colourFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType colour
        {
            get
            {
                return this.colourField;
            }
            set
            {
                this.colourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool colourSpecified
        {
            get
            {
                return this.colourFieldSpecified;
            }
            set
            {
                this.colourFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class TableRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

        private int rowsField;

        private bool rowsFieldSpecified;

        private int columnsField;

        private bool columnsFieldSpecified;

        private ColourSimpleType lineColourField;

        private bool lineColourFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool lineSeparatorsField;

        private bool lineSeparatorsFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int rows
        {
            get
            {
                return this.rowsField;
            }
            set
            {
                this.rowsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool rowsSpecified
        {
            get
            {
                return this.rowsFieldSpecified;
            }
            set
            {
                this.rowsFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int columns
        {
            get
            {
                return this.columnsField;
            }
            set
            {
                this.columnsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool columnsSpecified
        {
            get
            {
                return this.columnsFieldSpecified;
            }
            set
            {
                this.columnsFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType lineColour
        {
            get
            {
                return this.lineColourField;
            }
            set
            {
                this.lineColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool lineColourSpecified
        {
            get
            {
                return this.lineColourFieldSpecified;
            }
            set
            {
                this.lineColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ColourSimpleType bgColour
        {
            get
            {
                return this.bgColourField;
            }
            set
            {
                this.bgColourField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool bgColourSpecified
        {
            get
            {
                return this.bgColourFieldSpecified;
            }
            set
            {
                this.bgColourFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool lineSeparators
        {
            get
            {
                return this.lineSeparatorsField;
            }
            set
            {
                this.lineSeparatorsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool lineSeparatorsSpecified
        {
            get
            {
                return this.lineSeparatorsFieldSpecified;
            }
            set
            {
                this.lineSeparatorsFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool embText
        {
            get
            {
                return this.embTextField;
            }
            set
            {
                this.embTextField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool embTextSpecified
        {
            get
            {
                return this.embTextFieldSpecified;
            }
            set
            {
                this.embTextFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class TextRegionType : RegionType
    {

        private TextLineType[] textLineField;

        private TextEquivType textEquivField;

        private TextStyleType textStyleField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private TextTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private int leadingField;

        private bool leadingFieldSpecified;

        private ReadingDirectionSimpleType readingDirectionField;

        private bool readingDirectionFieldSpecified;

        private float readingOrientationField;

        private bool readingOrientationFieldSpecified;

        private bool indentedField;

        private bool indentedFieldSpecified;

        private AlignSimpleType alignField;

        private bool alignFieldSpecified;

        private LanguageSimpleType primaryLanguageField;

        private bool primaryLanguageFieldSpecified;

        private LanguageSimpleType secondaryLanguageField;

        private bool secondaryLanguageFieldSpecified;

        private ScriptSimpleType primaryScriptField;

        private bool primaryScriptFieldSpecified;

        private ScriptSimpleType secondaryScriptField;

        private bool secondaryScriptFieldSpecified;

        private ProductionSimpleType productionField;

        private bool productionFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("TextLine")]
        public TextLineType[] TextLine
        {
            get
            {
                return this.textLineField;
            }
            set
            {
                this.textLineField = value;
            }
        }

        /// <remarks/>
        public TextEquivType TextEquiv
        {
            get
            {
                return this.textEquivField;
            }
            set
            {
                this.textEquivField = value;
            }
        }

        /// <remarks/>
        public TextStyleType TextStyle
        {
            get
            {
                return this.textStyleField;
            }
            set
            {
                this.textStyleField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float orientation
        {
            get
            {
                return this.orientationField;
            }
            set
            {
                this.orientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool orientationSpecified
        {
            get
            {
                return this.orientationFieldSpecified;
            }
            set
            {
                this.orientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public TextTypeSimpleType type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool typeSpecified
        {
            get
            {
                return this.typeFieldSpecified;
            }
            set
            {
                this.typeFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int leading
        {
            get
            {
                return this.leadingField;
            }
            set
            {
                this.leadingField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool leadingSpecified
        {
            get
            {
                return this.leadingFieldSpecified;
            }
            set
            {
                this.leadingFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ReadingDirectionSimpleType readingDirection
        {
            get
            {
                return this.readingDirectionField;
            }
            set
            {
                this.readingDirectionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool readingDirectionSpecified
        {
            get
            {
                return this.readingDirectionFieldSpecified;
            }
            set
            {
                this.readingDirectionFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float readingOrientation
        {
            get
            {
                return this.readingOrientationField;
            }
            set
            {
                this.readingOrientationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool readingOrientationSpecified
        {
            get
            {
                return this.readingOrientationFieldSpecified;
            }
            set
            {
                this.readingOrientationFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool indented
        {
            get
            {
                return this.indentedField;
            }
            set
            {
                this.indentedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool indentedSpecified
        {
            get
            {
                return this.indentedFieldSpecified;
            }
            set
            {
                this.indentedFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public AlignSimpleType align
        {
            get
            {
                return this.alignField;
            }
            set
            {
                this.alignField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool alignSpecified
        {
            get
            {
                return this.alignFieldSpecified;
            }
            set
            {
                this.alignFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public LanguageSimpleType primaryLanguage
        {
            get
            {
                return this.primaryLanguageField;
            }
            set
            {
                this.primaryLanguageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool primaryLanguageSpecified
        {
            get
            {
                return this.primaryLanguageFieldSpecified;
            }
            set
            {
                this.primaryLanguageFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public LanguageSimpleType secondaryLanguage
        {
            get
            {
                return this.secondaryLanguageField;
            }
            set
            {
                this.secondaryLanguageField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool secondaryLanguageSpecified
        {
            get
            {
                return this.secondaryLanguageFieldSpecified;
            }
            set
            {
                this.secondaryLanguageFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ScriptSimpleType primaryScript
        {
            get
            {
                return this.primaryScriptField;
            }
            set
            {
                this.primaryScriptField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool primaryScriptSpecified
        {
            get
            {
                return this.primaryScriptFieldSpecified;
            }
            set
            {
                this.primaryScriptFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ScriptSimpleType secondaryScript
        {
            get
            {
                return this.secondaryScriptField;
            }
            set
            {
                this.secondaryScriptField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool secondaryScriptSpecified
        {
            get
            {
                return this.secondaryScriptFieldSpecified;
            }
            set
            {
                this.secondaryScriptFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public ProductionSimpleType production
        {
            get
            {
                return this.productionField;
            }
            set
            {
                this.productionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool productionSpecified
        {
            get
            {
                return this.productionFieldSpecified;
            }
            set
            {
                this.productionFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum TextTypeSimpleType
    {

        /// <remarks/>
        paragraph,

        /// <remarks/>
        heading,

        /// <remarks/>
        caption,

        /// <remarks/>
        header,

        /// <remarks/>
        footer,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("page-number")]
        pagenumber,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("drop-capital")]
        dropcapital,

        /// <remarks/>
        credit,

        /// <remarks/>
        floating,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("signature-mark")]
        signaturemark,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("catch-word")]
        catchword,

        /// <remarks/>
        marginalia,

        /// <remarks/>
        footnote,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("footnote-continued")]
        footnotecontinued,

        /// <remarks/>
        endnote,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("TOC-entry")]
        TOCentry,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum ReadingDirectionSimpleType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("left-to-right")]
        lefttoright,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("right-to-left")]
        righttoleft,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("top-to-bottom")]
        toptobottom,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("bottom-to-top")]
        bottomtotop,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum AlignSimpleType
    {

        /// <remarks/>
        left,

        /// <remarks/>
        centre,

        /// <remarks/>
        right,

        /// <remarks/>
        justify,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum ScriptSimpleType
    {

        /// <remarks/>
        Arabic,

        /// <remarks/>
        Bengali,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Chinese-simplified")]
        Chinesesimplified,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Chinese-traditional")]
        Chinesetraditional,

        /// <remarks/>
        Cyrillic,

        /// <remarks/>
        Devangari,

        /// <remarks/>
        Ethiopic,

        /// <remarks/>
        Greek,

        /// <remarks/>
        Gujarati,

        /// <remarks/>
        Gurmukhi,

        /// <remarks/>
        Hebrew,

        /// <remarks/>
        Latin,

        /// <remarks/>
        Thai,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class UnknownRegionType : RegionType
    {
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class RelationType
    {

        private RegionRefType[] regionRefField;

        private RelationTypeType typeField;

        private string customField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("RegionRef")]
        public RegionRefType[] RegionRef
        {
            get
            {
                return this.regionRefField;
            }
            set
            {
                this.regionRefField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public RelationTypeType type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string custom
        {
            get
            {
                return this.customField;
            }
            set
            {
                this.customField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class RegionRefType
    {

        private string regionRefField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "IDREF")]
        public string regionRef
        {
            get
            {
                return this.regionRefField;
            }
            set
            {
                this.regionRefField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum RelationTypeType
    {

        /// <remarks/>
        link,

        /// <remarks/>
        join,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class RelationsType
    {

        private RelationType[] relationField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Relation")]
        public RelationType[] Relation
        {
            get
            {
                return this.relationField;
            }
            set
            {
                this.relationField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class LayerType
    {

        private RegionRefType[] regionRefField;

        private string idField;

        private int zIndexField;

        private string captionField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("RegionRef")]
        public RegionRefType[] RegionRef
        {
            get
            {
                return this.regionRefField;
            }
            set
            {
                this.regionRefField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int zIndex
        {
            get
            {
                return this.zIndexField;
            }
            set
            {
                this.zIndexField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string caption
        {
            get
            {
                return this.captionField;
            }
            set
            {
                this.captionField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class LayersType
    {

        private LayerType[] layerField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Layer")]
        public LayerType[] Layer
        {
            get
            {
                return this.layerField;
            }
            set
            {
                this.layerField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class UnorderedGroupType
    {

        private object[] itemsField;

        private string idField;

        private string captionField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("OrderedGroup", typeof(OrderedGroupType))]
        [System.Xml.Serialization.XmlElementAttribute("RegionRef", typeof(RegionRefType))]
        [System.Xml.Serialization.XmlElementAttribute("UnorderedGroup", typeof(UnorderedGroupType))]
        public object[] Items
        {
            get
            {
                return this.itemsField;
            }
            set
            {
                this.itemsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string caption
        {
            get
            {
                return this.captionField;
            }
            set
            {
                this.captionField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class OrderedGroupType
    {

        private object[] itemsField;

        private string idField;

        private string captionField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("OrderedGroupIndexed", typeof(OrderedGroupIndexedType))]
        [System.Xml.Serialization.XmlElementAttribute("RegionRefIndexed", typeof(RegionRefIndexedType))]
        [System.Xml.Serialization.XmlElementAttribute("UnorderedGroupIndexed", typeof(UnorderedGroupIndexedType))]
        public object[] Items
        {
            get
            {
                return this.itemsField;
            }
            set
            {
                this.itemsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string caption
        {
            get
            {
                return this.captionField;
            }
            set
            {
                this.captionField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class OrderedGroupIndexedType
    {

        private object[] itemsField;

        private string idField;

        private int indexField;

        private string captionField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("OrderedGroupIndexed", typeof(OrderedGroupIndexedType))]
        [System.Xml.Serialization.XmlElementAttribute("RegionRefIndexed", typeof(RegionRefIndexedType))]
        [System.Xml.Serialization.XmlElementAttribute("UnorderedGroupIndexed", typeof(UnorderedGroupIndexedType))]
        public object[] Items
        {
            get
            {
                return this.itemsField;
            }
            set
            {
                this.itemsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int index
        {
            get
            {
                return this.indexField;
            }
            set
            {
                this.indexField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string caption
        {
            get
            {
                return this.captionField;
            }
            set
            {
                this.captionField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class RegionRefIndexedType
    {

        private int indexField;

        private string regionRefField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int index
        {
            get
            {
                return this.indexField;
            }
            set
            {
                this.indexField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "IDREF")]
        public string regionRef
        {
            get
            {
                return this.regionRefField;
            }
            set
            {
                this.regionRefField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class UnorderedGroupIndexedType
    {

        private object[] itemsField;

        private string idField;

        private int indexField;

        private string captionField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("OrderedGroup", typeof(OrderedGroupType))]
        [System.Xml.Serialization.XmlElementAttribute("RegionRef", typeof(RegionRefType))]
        [System.Xml.Serialization.XmlElementAttribute("UnorderedGroup", typeof(UnorderedGroupType))]
        public object[] Items
        {
            get
            {
                return this.itemsField;
            }
            set
            {
                this.itemsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "ID")]
        public string id
        {
            get
            {
                return this.idField;
            }
            set
            {
                this.idField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int index
        {
            get
            {
                return this.indexField;
            }
            set
            {
                this.indexField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string caption
        {
            get
            {
                return this.captionField;
            }
            set
            {
                this.captionField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class ReadingOrderType
    {

        private object itemField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("OrderedGroup", typeof(OrderedGroupType))]
        [System.Xml.Serialization.XmlElementAttribute("UnorderedGroup", typeof(UnorderedGroupType))]
        public object Item
        {
            get
            {
                return this.itemField;
            }
            set
            {
                this.itemField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class PrintSpaceType
    {

        private CoordsType coordsField;

        /// <remarks/>
        public CoordsType Coords
        {
            get
            {
                return this.coordsField;
            }
            set
            {
                this.coordsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class BorderType
    {

        private CoordsType coordsField;

        /// <remarks/>
        public CoordsType Coords
        {
            get
            {
                return this.coordsField;
            }
            set
            {
                this.coordsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class AlternativeImageType
    {

        private string filenameField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string filename
        {
            get
            {
                return this.filenameField;
            }
            set
            {
                this.filenameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string comments
        {
            get
            {
                return this.commentsField;
            }
            set
            {
                this.commentsField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public partial class PageType
    {

        private AlternativeImageType[] alternativeImageField;

        private BorderType borderField;

        private PrintSpaceType printSpaceField;

        private ReadingOrderType readingOrderField;

        private LayersType layersField;

        private RelationsType relationsField;

        private RegionType[] itemsField;

        private string imageFilenameField;

        private int imageWidthField;

        private int imageHeightField;

        private string customField;

        private PageTypeSimpleType typeField;

        private bool typeFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AlternativeImage")]
        public AlternativeImageType[] AlternativeImage
        {
            get
            {
                return this.alternativeImageField;
            }
            set
            {
                this.alternativeImageField = value;
            }
        }

        /// <remarks/>
        public BorderType Border
        {
            get
            {
                return this.borderField;
            }
            set
            {
                this.borderField = value;
            }
        }

        /// <remarks/>
        public PrintSpaceType PrintSpace
        {
            get
            {
                return this.printSpaceField;
            }
            set
            {
                this.printSpaceField = value;
            }
        }

        /// <remarks/>
        public ReadingOrderType ReadingOrder
        {
            get
            {
                return this.readingOrderField;
            }
            set
            {
                this.readingOrderField = value;
            }
        }

        /// <remarks/>
        public LayersType Layers
        {
            get
            {
                return this.layersField;
            }
            set
            {
                this.layersField = value;
            }
        }

        /// <remarks/>
        public RelationsType Relations
        {
            get
            {
                return this.relationsField;
            }
            set
            {
                this.relationsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AdvertRegion", typeof(AdvertRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChartRegion", typeof(ChartRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChemRegion", typeof(ChemRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("GraphicRegion", typeof(GraphicRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ImageRegion", typeof(ImageRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("LineDrawingRegion", typeof(LineDrawingRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("MathsRegion", typeof(MathsRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("MusicRegion", typeof(MusicRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("NoiseRegion", typeof(NoiseRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("SeparatorRegion", typeof(SeparatorRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TableRegion", typeof(TableRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TextRegion", typeof(TextRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("UnknownRegion", typeof(UnknownRegionType))]
        public RegionType[] Items
        {
            get
            {
                return this.itemsField;
            }
            set
            {
                this.itemsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string imageFilename
        {
            get
            {
                return this.imageFilenameField;
            }
            set
            {
                this.imageFilenameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int imageWidth
        {
            get
            {
                return this.imageWidthField;
            }
            set
            {
                this.imageWidthField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int imageHeight
        {
            get
            {
                return this.imageHeightField;
            }
            set
            {
                this.imageHeightField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string custom
        {
            get
            {
                return this.customField;
            }
            set
            {
                this.customField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public PageTypeSimpleType type
        {
            get
            {
                return this.typeField;
            }
            set
            {
                this.typeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool typeSpecified
        {
            get
            {
                return this.typeFieldSpecified;
            }
            set
            {
                this.typeFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2013-07-15")]
    public enum PageTypeSimpleType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("front-cover")]
        frontcover,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("back-cover")]
        backcover,

        /// <remarks/>
        title,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("table-of-contents")]
        tableofcontents,

        /// <remarks/>
        index,

        /// <remarks/>
        content,

        /// <remarks/>
        blank,

        /// <remarks/>
        other,
    }

}
