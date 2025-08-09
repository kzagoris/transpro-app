using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Transpro.PAGE.PAGE2018
{
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    [System.Xml.Serialization.XmlRootAttribute("PcGts", Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15", IsNullable = false)]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class MetadataType
    {

        private string creatorField;

        private System.DateTime createdField;

        private System.DateTime lastChangeField;

        private string commentsField;

        private UserAttributeType[] userDefinedField;

        private MetadataItemType[] metadataItemField;

        private string externalRefField;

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

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("MetadataItem")]
        public MetadataItemType[] MetadataItem
        {
            get
            {
                return this.metadataItemField;
            }
            set
            {
                this.metadataItemField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string externalRef
        {
            get
            {
                return this.externalRefField;
            }
            set
            {
                this.externalRefField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class UserAttributeType
    {

        private string nameField;

        private string descriptionField;

        private UserAttributeTypeType typeField;

        private bool typeFieldSpecified;

        private string valueField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string description
        {
            get
            {
                return this.descriptionField;
            }
            set
            {
                this.descriptionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public UserAttributeTypeType type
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
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum UserAttributeTypeType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:string")]
        xsdstring,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:integer")]
        xsdinteger,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:boolean")]
        xsdboolean,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:float")]
        xsdfloat,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class GridPointsType
    {

        private int indexField;

        private string pointsField;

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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class TextStyleType
    {

        private string fontFamilyField;

        private bool serifField;

        private bool serifFieldSpecified;

        private bool monospaceField;

        private bool monospaceFieldSpecified;

        private float fontSizeField;

        private bool fontSizeFieldSpecified;

        private string xHeightField;

        private int kerningField;

        private bool kerningFieldSpecified;

        private ColourSimpleType textColourField;

        private bool textColourFieldSpecified;

        private string textColourRgbField;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private string bgColourRgbField;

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
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
        public string xHeight
        {
            get
            {
                return this.xHeightField;
            }
            set
            {
                this.xHeightField = value;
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
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
        public string textColourRgb
        {
            get
            {
                return this.textColourRgbField;
            }
            set
            {
                this.textColourRgbField = value;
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
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
        public string bgColourRgb
        {
            get
            {
                return this.bgColourRgbField;
            }
            set
            {
                this.bgColourRgbField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class TextEquivType
    {

        private string plainTextField;

        private string unicodeField;

        private string indexField;

        private float confField;

        private bool confFieldSpecified;

        private TextDataTypeSimpleType dataTypeField;

        private bool dataTypeFieldSpecified;

        private string dataTypeDetailsField;

        private string commentsField;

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
        [System.Xml.Serialization.XmlAttributeAttribute(DataType = "integer")]
        public string index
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

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public TextDataTypeSimpleType dataType
        {
            get
            {
                return this.dataTypeField;
            }
            set
            {
                this.dataTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool dataTypeSpecified
        {
            get
            {
                return this.dataTypeFieldSpecified;
            }
            set
            {
                this.dataTypeFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string dataTypeDetails
        {
            get
            {
                return this.dataTypeDetailsField;
            }
            set
            {
                this.dataTypeDetailsField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum TextDataTypeSimpleType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:decimal")]
        xsddecimal,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:float")]
        xsdfloat,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:integer")]
        xsdinteger,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:boolean")]
        xsdboolean,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:date")]
        xsddate,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:time")]
        xsdtime,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:dateTime")]
        xsddateTime,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("xsd:string")]
        xsdstring,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(GraphemeGroupType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(NonPrintingCharType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(GraphemeType))]
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class GraphemeBaseType
    {

        private TextEquivType[] textEquivField;

        private string idField;

        private int indexField;

        private bool ligatureField;

        private bool ligatureFieldSpecified;

        private GraphemeBaseTypeCharType charTypeField;

        private bool charTypeFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("TextEquiv")]
        public TextEquivType[] TextEquiv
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
        public GraphemeBaseTypeCharType charType
        {
            get
            {
                return this.charTypeField;
            }
            set
            {
                this.charTypeField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool charTypeSpecified
        {
            get
            {
                return this.charTypeFieldSpecified;
            }
            set
            {
                this.charTypeFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum GraphemeBaseTypeCharType
    {

        /// <remarks/>
        @base,

        /// <remarks/>
        combining,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class GraphemeGroupType : GraphemeBaseType
    {

        private GraphemeBaseType[] itemsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Grapheme", typeof(GraphemeType))]
        [System.Xml.Serialization.XmlElementAttribute("NonPrintingChar", typeof(NonPrintingCharType))]
        public GraphemeBaseType[] Items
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class GraphemeType : GraphemeBaseType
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class CoordsType
    {

        private string pointsField;

        private float confField;

        private bool confFieldSpecified;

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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class NonPrintingCharType : GraphemeBaseType
    {
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class GlyphType
    {

        private AlternativeImageType[] alternativeImageField;

        private CoordsType coordsField;

        private GraphemeBaseType[] graphemesField;

        private TextEquivType[] textEquivField;

        private TextStyleType textStyleField;

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private string idField;

        private bool ligatureField;

        private bool ligatureFieldSpecified;

        private bool symbolField;

        private bool symbolFieldSpecified;

        private ScriptSimpleType scriptField;

        private bool scriptFieldSpecified;

        private ProductionSimpleType productionField;

        private bool productionFieldSpecified;

        private string customField;

        private string commentsField;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("Grapheme", typeof(GraphemeType), IsNullable = false)]
        [System.Xml.Serialization.XmlArrayItemAttribute("GraphemeGroup", typeof(GraphemeGroupType), IsNullable = false)]
        [System.Xml.Serialization.XmlArrayItemAttribute("NonPrintingChar", typeof(NonPrintingCharType), IsNullable = false)]
        public GraphemeBaseType[] Graphemes
        {
            get
            {
                return this.graphemesField;
            }
            set
            {
                this.graphemesField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("TextEquiv")]
        public TextEquivType[] TextEquiv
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
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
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
        public ScriptSimpleType script
        {
            get
            {
                return this.scriptField;
            }
            set
            {
                this.scriptField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool scriptSpecified
        {
            get
            {
                return this.scriptFieldSpecified;
            }
            set
            {
                this.scriptFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class AlternativeImageType
    {

        private string filenameField;

        private string commentsField;

        private float confField;

        private bool confFieldSpecified;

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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class LabelsType
    {

        private LabelType[] labelField;

        private string externalModelField;

        private string externalIdField;

        private string prefixField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Label")]
        public LabelType[] Label
        {
            get
            {
                return this.labelField;
            }
            set
            {
                this.labelField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string externalModel
        {
            get
            {
                return this.externalModelField;
            }
            set
            {
                this.externalModelField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string externalId
        {
            get
            {
                return this.externalIdField;
            }
            set
            {
                this.externalIdField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string prefix
        {
            get
            {
                return this.prefixField;
            }
            set
            {
                this.prefixField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class LabelType
    {

        private string valueField;

        private string typeField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum ScriptSimpleType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Adlm - Adlam")]
        AdlmAdlam,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Afak - Afaka")]
        AfakAfaka,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Aghb - Caucasian Albanian")]
        AghbCaucasianAlbanian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Ahom - Ahom, Tai Ahom")]
        AhomAhomTaiAhom,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Arab - Arabic")]
        ArabArabic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Aran - Arabic (Nastaliq variant)")]
        AranArabicNastaliqvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Armi - Imperial Aramaic")]
        ArmiImperialAramaic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Armn - Armenian")]
        ArmnArmenian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Avst - Avestan")]
        AvstAvestan,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Bali - Balinese")]
        BaliBalinese,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Bamu - Bamum")]
        BamuBamum,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Bass - Bassa Vah")]
        BassBassaVah,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Batk - Batak")]
        BatkBatak,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Beng - Bengali")]
        BengBengali,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Bhks - Bhaiksuki")]
        BhksBhaiksuki,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Blis - Blissymbols")]
        BlisBlissymbols,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Bopo - Bopomofo")]
        BopoBopomofo,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Brah - Brahmi")]
        BrahBrahmi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Brai - Braille")]
        BraiBraille,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Bugi - Buginese")]
        BugiBuginese,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Buhd - Buhid")]
        BuhdBuhid,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cakm - Chakma")]
        CakmChakma,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cans - Unified Canadian Aboriginal Syllabics")]
        CansUnifiedCanadianAboriginalSyllabics,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cari - Carian")]
        CariCarian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cham - Cham")]
        ChamCham,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cher - Cherokee")]
        CherCherokee,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cirt - Cirth")]
        CirtCirth,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Copt - Coptic")]
        CoptCoptic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cprt - Cypriot")]
        CprtCypriot,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cyrl - Cyrillic")]
        CyrlCyrillic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Cyrs - Cyrillic (Old Church Slavonic variant)")]
        CyrsCyrillicOldChurchSlavonicvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Deva - Devanagari (Nagari)")]
        DevaDevanagariNagari,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Dsrt - Deseret (Mormon)")]
        DsrtDeseretMormon,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Dupl - Duployan shorthand, Duployan stenography")]
        DuplDuployanshorthandDuployanstenography,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Egyd - Egyptian demotic")]
        EgydEgyptiandemotic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Egyh - Egyptian hieratic")]
        EgyhEgyptianhieratic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Egyp - Egyptian hieroglyphs")]
        EgypEgyptianhieroglyphs,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Elba - Elbasan")]
        ElbaElbasan,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Ethi - Ethiopic")]
        EthiEthiopic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Geok - Khutsuri (Asomtavruli and Nuskhuri)")]
        GeokKhutsuriAsomtavruliandNuskhuri,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Geor - Georgian (Mkhedruli)")]
        GeorGeorgianMkhedruli,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Glag - Glagolitic")]
        GlagGlagolitic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Goth - Gothic")]
        GothGothic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Gran - Grantha")]
        GranGrantha,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Grek - Greek")]
        GrekGreek,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Gujr - Gujarati")]
        GujrGujarati,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Guru - Gurmukhi")]
        GuruGurmukhi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hanb - Han with Bopomofo")]
        HanbHanwithBopomofo,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hang - Hangul")]
        HangHangul,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hani - Han (Hanzi, Kanji, Hanja)")]
        HaniHanHanziKanjiHanja,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hano - Hanunoo (Hanunóo)")]
        HanoHanunooHanunóo,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hans - Han (Simplified variant)")]
        HansHanSimplifiedvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hant - Han (Traditional variant)")]
        HantHanTraditionalvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hatr - Hatran")]
        HatrHatran,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hebr - Hebrew")]
        HebrHebrew,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hira - Hiragana")]
        HiraHiragana,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hluw - Anatolian Hieroglyphs")]
        HluwAnatolianHieroglyphs,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hmng - Pahawh Hmong")]
        HmngPahawhHmong,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hrkt - Japanese syllabaries")]
        HrktJapanesesyllabaries,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Hung - Old Hungarian (Hungarian Runic)")]
        HungOldHungarianHungarianRunic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Inds - Indus (Harappan)")]
        IndsIndusHarappan,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Ital - Old Italic (Etruscan, Oscan etc.)")]
        ItalOldItalicEtruscanOscanetc,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Jamo - Jamo")]
        JamoJamo,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Java - Javanese")]
        JavaJavanese,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Jpan - Japanese")]
        JpanJapanese,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Jurc - Jurchen")]
        JurcJurchen,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Kali - Kayah Li")]
        KaliKayahLi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Kana - Katakana")]
        KanaKatakana,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Khar - Kharoshthi")]
        KharKharoshthi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Khmr - Khmer")]
        KhmrKhmer,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Khoj - Khojki")]
        KhojKhojki,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Kitl - Khitan large script")]
        KitlKhitanlargescript,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Kits - Khitan small script")]
        KitsKhitansmallscript,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Knda - Kannada")]
        KndaKannada,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Kore - Korean (alias for Hangul + Han)")]
        KoreKoreanaliasforHangulHan,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Kpel - Kpelle")]
        KpelKpelle,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Kthi - Kaithi")]
        KthiKaithi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Lana - Tai Tham (Lanna)")]
        LanaTaiThamLanna,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Laoo - Lao")]
        LaooLao,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Latf - Latin (Fraktur variant)")]
        LatfLatinFrakturvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Latg - Latin (Gaelic variant)")]
        LatgLatinGaelicvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Latn - Latin")]
        LatnLatin,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Leke - Leke")]
        LekeLeke,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Lepc - Lepcha (Róng)")]
        LepcLepchaRóng,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Limb - Limbu")]
        LimbLimbu,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Lina - Linear A")]
        LinaLinearA,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Linb - Linear B")]
        LinbLinearB,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Lisu - Lisu (Fraser)")]
        LisuLisuFraser,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Loma - Loma")]
        LomaLoma,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Lyci - Lycian")]
        LyciLycian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Lydi - Lydian")]
        LydiLydian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mahj - Mahajani")]
        MahjMahajani,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mand - Mandaic, Mandaean")]
        MandMandaicMandaean,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mani - Manichaean")]
        ManiManichaean,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Marc - Marchen")]
        MarcMarchen,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Maya - Mayan hieroglyphs")]
        MayaMayanhieroglyphs,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mend - Mende Kikakui")]
        MendMendeKikakui,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Merc - Meroitic Cursive")]
        MercMeroiticCursive,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mero - Meroitic Hieroglyphs")]
        MeroMeroiticHieroglyphs,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mlym - Malayalam")]
        MlymMalayalam,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Modi - Modi, Moḍī")]
        ModiModiMoḍī,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mong - Mongolian")]
        MongMongolian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Moon - Moon (Moon code, Moon script, Moon type)")]
        MoonMoonMooncodeMoonscriptMoontype,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mroo - Mro, Mru")]
        MrooMroMru,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mtei - Meitei Mayek (Meithei, Meetei)")]
        MteiMeiteiMayekMeitheiMeetei,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mult - Multani")]
        MultMultani,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Mymr - Myanmar (Burmese)")]
        MymrMyanmarBurmese,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Narb - Old North Arabian (Ancient North Arabian)")]
        NarbOldNorthArabianAncientNorthArabian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Nbat - Nabataean")]
        NbatNabataean,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Newa - Newa, Newar, Newari")]
        NewaNewaNewarNewari,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Nkgb - Nakhi Geba")]
        NkgbNakhiGeba,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Nkoo - N’Ko")]
        NkooNKo,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Nshu - Nüshu")]
        NshuNüshu,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Ogam - Ogham")]
        OgamOgham,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Olck - Ol Chiki (Ol Cemet’, Ol, Santali)")]
        OlckOlChikiOlCemetOlSantali,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Orkh - Old Turkic, Orkhon Runic")]
        OrkhOldTurkicOrkhonRunic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Orya - Oriya")]
        OryaOriya,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Osge - Osage")]
        OsgeOsage,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Osma - Osmanya")]
        OsmaOsmanya,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Palm - Palmyrene")]
        PalmPalmyrene,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Pauc - Pau Cin Hau")]
        PaucPauCinHau,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Perm - Old Permic")]
        PermOldPermic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Phag - Phags-pa")]
        PhagPhagspa,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Phli - Inscriptional Pahlavi")]
        PhliInscriptionalPahlavi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Phlp - Psalter Pahlavi")]
        PhlpPsalterPahlavi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Phlv - Book Pahlavi")]
        PhlvBookPahlavi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Phnx - Phoenician")]
        PhnxPhoenician,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Piqd - Klingon (KLI pIqaD)")]
        PiqdKlingonKLIpIqaD,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Plrd - Miao (Pollard)")]
        PlrdMiaoPollard,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Prti - Inscriptional Parthian")]
        PrtiInscriptionalParthian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Rjng - Rejang (Redjang, Kaganga)")]
        RjngRejangRedjangKaganga,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Roro - Rongorongo")]
        RoroRongorongo,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Runr - Runic")]
        RunrRunic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Samr - Samaritan")]
        SamrSamaritan,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sara - Sarati")]
        SaraSarati,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sarb - Old South Arabian")]
        SarbOldSouthArabian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Saur - Saurashtra")]
        SaurSaurashtra,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sgnw - SignWriting")]
        SgnwSignWriting,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Shaw - Shavian (Shaw)")]
        ShawShavianShaw,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Shrd - Sharada, Śāradā")]
        ShrdSharadaŚāradā,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sidd - Siddham")]
        SiddSiddham,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sind - Khudawadi, Sindhi")]
        SindKhudawadiSindhi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sinh - Sinhala")]
        SinhSinhala,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sora - Sora Sompeng")]
        SoraSoraSompeng,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sund - Sundanese")]
        SundSundanese,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Sylo - Syloti Nagri")]
        SyloSylotiNagri,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Syrc - Syriac")]
        SyrcSyriac,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Syre - Syriac (Estrangelo variant)")]
        SyreSyriacEstrangelovariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Syrj - Syriac (Western variant)")]
        SyrjSyriacWesternvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Syrn - Syriac (Eastern variant)")]
        SyrnSyriacEasternvariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tagb - Tagbanwa")]
        TagbTagbanwa,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Takr - Takri")]
        TakrTakri,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tale - Tai Le")]
        TaleTaiLe,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Talu - New Tai Lue")]
        TaluNewTaiLue,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Taml - Tamil")]
        TamlTamil,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tang - Tangut")]
        TangTangut,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tavt - Tai Viet")]
        TavtTaiViet,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Telu - Telugu")]
        TeluTelugu,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Teng - Tengwar")]
        TengTengwar,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tfng - Tifinagh (Berber)")]
        TfngTifinaghBerber,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tglg - Tagalog (Baybayin, Alibata)")]
        TglgTagalogBaybayinAlibata,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Thaa - Thaana")]
        ThaaThaana,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Thai - Thai")]
        ThaiThai,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tibt - Tibetan")]
        TibtTibetan,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Tirh - Tirhuta")]
        TirhTirhuta,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Ugar - Ugaritic")]
        UgarUgaritic,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Vaii - Vai")]
        VaiiVai,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Visp - Visible Speech")]
        VispVisibleSpeech,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Wara - Warang Citi (Varang Kshiti)")]
        WaraWarangCitiVarangKshiti,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Wole - Woleai")]
        WoleWoleai,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Xpeo - Old Persian")]
        XpeoOldPersian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Xsux - Cuneiform, Sumero-Akkadian")]
        XsuxCuneiformSumeroAkkadian,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Yiii - Yi")]
        YiiiYi,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Zinh - Code for inherited script")]
        ZinhCodeforinheritedscript,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Zmth - Mathematical notation")]
        ZmthMathematicalnotation,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Zsye - Symbols (Emoji variant)")]
        ZsyeSymbolsEmojivariant,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Zsym - Symbols")]
        ZsymSymbols,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Zxxx - Code for unwritten documents")]
        ZxxxCodeforunwrittendocuments,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Zyyy - Code for undetermined script")]
        ZyyyCodeforundeterminedscript,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("Zzzz - Code for uncoded script")]
        ZzzzCodeforuncodedscript,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class WordType
    {

        private AlternativeImageType[] alternativeImageField;

        private CoordsType coordsField;

        private GlyphType[] glyphField;

        private TextEquivType[] textEquivField;

        private TextStyleType textStyleField;

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private string idField;

        private LanguageSimpleType languageField;

        private bool languageFieldSpecified;

        private ScriptSimpleType primaryScriptField;

        private bool primaryScriptFieldSpecified;

        private ScriptSimpleType secondaryScriptField;

        private bool secondaryScriptFieldSpecified;

        private ReadingDirectionSimpleType readingDirectionField;

        private bool readingDirectionFieldSpecified;

        private ProductionSimpleType productionField;

        private bool productionFieldSpecified;

        private string customField;

        private string commentsField;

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
        [System.Xml.Serialization.XmlElementAttribute("TextEquiv")]
        public TextEquivType[] TextEquiv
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
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class BaselineType
    {

        private string pointsField;

        private float confField;

        private bool confFieldSpecified;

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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class TextLineType
    {

        private AlternativeImageType[] alternativeImageField;

        private CoordsType coordsField;

        private BaselineType baselineField;

        private WordType[] wordField;

        private TextEquivType[] textEquivField;

        private TextStyleType textStyleField;

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private string idField;

        private LanguageSimpleType primaryLanguageField;

        private bool primaryLanguageFieldSpecified;

        private ScriptSimpleType primaryScriptField;

        private bool primaryScriptFieldSpecified;

        private ScriptSimpleType secondaryScriptField;

        private bool secondaryScriptFieldSpecified;

        private ReadingDirectionSimpleType readingDirectionField;

        private bool readingDirectionFieldSpecified;

        private ProductionSimpleType productionField;

        private bool productionFieldSpecified;

        private string customField;

        private string commentsField;

        private int indexField;

        private bool indexFieldSpecified;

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
        [System.Xml.Serialization.XmlElementAttribute("TextEquiv")]
        public TextEquivType[] TextEquiv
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
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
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
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool indexSpecified
        {
            get
            {
                return this.indexFieldSpecified;
            }
            set
            {
                this.indexFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class TableCellRoleType
    {

        private int rowIndexField;

        private int columnIndexField;

        private int rowSpanField;

        private bool rowSpanFieldSpecified;

        private int colSpanField;

        private bool colSpanFieldSpecified;

        private bool headerField;

        private bool headerFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int rowIndex
        {
            get
            {
                return this.rowIndexField;
            }
            set
            {
                this.rowIndexField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int columnIndex
        {
            get
            {
                return this.columnIndexField;
            }
            set
            {
                this.columnIndexField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int rowSpan
        {
            get
            {
                return this.rowSpanField;
            }
            set
            {
                this.rowSpanField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool rowSpanSpecified
        {
            get
            {
                return this.rowSpanFieldSpecified;
            }
            set
            {
                this.rowSpanFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int colSpan
        {
            get
            {
                return this.colSpanField;
            }
            set
            {
                this.colSpanField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool colSpanSpecified
        {
            get
            {
                return this.colSpanFieldSpecified;
            }
            set
            {
                this.colSpanFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool header
        {
            get
            {
                return this.headerField;
            }
            set
            {
                this.headerField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool headerSpecified
        {
            get
            {
                return this.headerFieldSpecified;
            }
            set
            {
                this.headerFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class RolesType
    {

        private TableCellRoleType tableCellRoleField;

        /// <remarks/>
        public TableCellRoleType TableCellRole
        {
            get
            {
                return this.tableCellRoleField;
            }
            set
            {
                this.tableCellRoleField = value;
            }
        }
    }

    /// <remarks/>
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(MapRegionType))]
    [System.Xml.Serialization.XmlIncludeAttribute(typeof(CustomRegionType))]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public abstract partial class RegionType
    {

        private AlternativeImageType[] alternativeImageField;

        private CoordsType coordsField;

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private RolesType rolesField;

        private RegionType[] itemsField;

        private string idField;

        private string customField;

        private string commentsField;

        private bool continuationField;

        private bool continuationFieldSpecified;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

        /// <remarks/>
        public RolesType Roles
        {
            get
            {
                return this.rolesField;
            }
            set
            {
                this.rolesField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AdvertRegion", typeof(AdvertRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChartRegion", typeof(ChartRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChemRegion", typeof(ChemRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("CustomRegion", typeof(CustomRegionType))]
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

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public bool continuation
        {
            get
            {
                return this.continuationField;
            }
            set
            {
                this.continuationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool continuationSpecified
        {
            get
            {
                return this.continuationFieldSpecified;
            }
            set
            {
                this.continuationFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class CustomRegionType : RegionType
    {

        private string typeField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string type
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class NoiseRegionType : RegionType
    {
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class TableRegionType : RegionType
    {

        private GridPointsType[] gridField;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("GridPoints", IsNullable = false)]
        public GridPointsType[] Grid
        {
            get
            {
                return this.gridField;
            }
            set
            {
                this.gridField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class TextRegionType : RegionType
    {

        private TextLineType[] textLineField;

        private TextEquivType[] textEquivField;

        private TextStyleType textStyleField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private TextTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private int leadingField;

        private bool leadingFieldSpecified;

        private ReadingDirectionSimpleType readingDirectionField;

        private bool readingDirectionFieldSpecified;

        private TextLineOrderSimpleType textLineOrderField;

        private bool textLineOrderFieldSpecified;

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
        [System.Xml.Serialization.XmlElementAttribute("TextEquiv")]
        public TextEquivType[] TextEquiv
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
        public TextLineOrderSimpleType textLineOrder
        {
            get
            {
                return this.textLineOrderField;
            }
            set
            {
                this.textLineOrderField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool textLineOrderSpecified
        {
            get
            {
                return this.textLineOrderFieldSpecified;
            }
            set
            {
                this.textLineOrderFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
        [System.Xml.Serialization.XmlEnumAttribute("list-label")]
        listlabel,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum TextLineOrderSimpleType
    {

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("top-to-bottom")]
        toptobottom,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("bottom-to-top")]
        bottomtotop,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("left-to-right")]
        lefttoright,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("right-to-left")]
        righttoleft,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class UnknownRegionType : RegionType
    {
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class MapRegionType : RegionType
    {

        private float orientationField;

        private bool orientationFieldSpecified;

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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class RelationType
    {

        private LabelsType[] labelsField;

        private RegionRefType sourceRegionRefField;

        private RegionRefType targetRegionRefField;

        private string idField;

        private RelationTypeType typeField;

        private bool typeFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

        /// <remarks/>
        public RegionRefType SourceRegionRef
        {
            get
            {
                return this.sourceRegionRefField;
            }
            set
            {
                this.sourceRegionRefField = value;
            }
        }

        /// <remarks/>
        public RegionRefType TargetRegionRef
        {
            get
            {
                return this.targetRegionRefField;
            }
            set
            {
                this.targetRegionRefField = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class UnorderedGroupType
    {

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private object[] itemsField;

        private string idField;

        private string regionRefField;

        private string captionField;

        private GroupTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private bool continuationField;

        private bool continuationFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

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

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public GroupTypeSimpleType type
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
        public bool continuation
        {
            get
            {
                return this.continuationField;
            }
            set
            {
                this.continuationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool continuationSpecified
        {
            get
            {
                return this.continuationFieldSpecified;
            }
            set
            {
                this.continuationFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class OrderedGroupType
    {

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private object[] itemsField;

        private string idField;

        private string regionRefField;

        private string captionField;

        private GroupTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private bool continuationField;

        private bool continuationFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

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

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public GroupTypeSimpleType type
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
        public bool continuation
        {
            get
            {
                return this.continuationField;
            }
            set
            {
                this.continuationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool continuationSpecified
        {
            get
            {
                return this.continuationFieldSpecified;
            }
            set
            {
                this.continuationFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class OrderedGroupIndexedType
    {

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private object[] itemsField;

        private string idField;

        private string regionRefField;

        private int indexField;

        private string captionField;

        private GroupTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private bool continuationField;

        private bool continuationFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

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

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public GroupTypeSimpleType type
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
        public bool continuation
        {
            get
            {
                return this.continuationField;
            }
            set
            {
                this.continuationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool continuationSpecified
        {
            get
            {
                return this.continuationFieldSpecified;
            }
            set
            {
                this.continuationFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class UnorderedGroupIndexedType
    {

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private object[] itemsField;

        private string idField;

        private string regionRefField;

        private int indexField;

        private string captionField;

        private GroupTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private bool continuationField;

        private bool continuationFieldSpecified;

        private string customField;

        private string commentsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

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

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public GroupTypeSimpleType type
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
        public bool continuation
        {
            get
            {
                return this.continuationField;
            }
            set
            {
                this.continuationField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool continuationSpecified
        {
            get
            {
                return this.continuationFieldSpecified;
            }
            set
            {
                this.continuationFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum GroupTypeSimpleType
    {

        /// <remarks/>
        paragraph,

        /// <remarks/>
        list,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("list-item")]
        listitem,

        /// <remarks/>
        figure,

        /// <remarks/>
        article,

        /// <remarks/>
        div,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class ReadingOrderType
    {

        private object itemField;

        private float confField;

        private bool confFieldSpecified;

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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class PageType
    {

        private AlternativeImageType[] alternativeImageField;

        private BorderType borderField;

        private PrintSpaceType printSpaceField;

        private ReadingOrderType readingOrderField;

        private LayersType layersField;

        private RelationsType relationsField;

        private UserAttributeType[] userDefinedField;

        private LabelsType[] labelsField;

        private RegionType[] itemsField;

        private string imageFilenameField;

        private int imageWidthField;

        private int imageHeightField;

        private float imageXResolutionField;

        private bool imageXResolutionFieldSpecified;

        private float imageYResolutionField;

        private bool imageYResolutionFieldSpecified;

        private PageTypeImageResolutionUnit imageResolutionUnitField;

        private bool imageResolutionUnitFieldSpecified;

        private string customField;

        private PageTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private LanguageSimpleType primaryLanguageField;

        private bool primaryLanguageFieldSpecified;

        private LanguageSimpleType secondaryLanguageField;

        private bool secondaryLanguageFieldSpecified;

        private ScriptSimpleType primaryScriptField;

        private bool primaryScriptFieldSpecified;

        private ScriptSimpleType secondaryScriptField;

        private bool secondaryScriptFieldSpecified;

        private ReadingDirectionSimpleType readingDirectionField;

        private bool readingDirectionFieldSpecified;

        private TextLineOrderSimpleType textLineOrderField;

        private bool textLineOrderFieldSpecified;

        private float confField;

        private bool confFieldSpecified;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("UserAttribute", IsNullable = false)]
        public UserAttributeType[] UserDefined
        {
            get
            {
                return this.userDefinedField;
            }
            set
            {
                this.userDefinedField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("AdvertRegion", typeof(AdvertRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChartRegion", typeof(ChartRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ChemRegion", typeof(ChemRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("CustomRegion", typeof(CustomRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("GraphicRegion", typeof(GraphicRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ImageRegion", typeof(ImageRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("LineDrawingRegion", typeof(LineDrawingRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("MapRegion", typeof(MapRegionType))]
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
        public float imageXResolution
        {
            get
            {
                return this.imageXResolutionField;
            }
            set
            {
                this.imageXResolutionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool imageXResolutionSpecified
        {
            get
            {
                return this.imageXResolutionFieldSpecified;
            }
            set
            {
                this.imageXResolutionFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public float imageYResolution
        {
            get
            {
                return this.imageYResolutionField;
            }
            set
            {
                this.imageYResolutionField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool imageYResolutionSpecified
        {
            get
            {
                return this.imageYResolutionFieldSpecified;
            }
            set
            {
                this.imageYResolutionFieldSpecified = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public PageTypeImageResolutionUnit imageResolutionUnit
        {
            get
            {
                return this.imageResolutionUnitField;
            }
            set
            {
                this.imageResolutionUnitField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool imageResolutionUnitSpecified
        {
            get
            {
                return this.imageResolutionUnitFieldSpecified;
            }
            set
            {
                this.imageResolutionUnitFieldSpecified = value;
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
        public TextLineOrderSimpleType textLineOrder
        {
            get
            {
                return this.textLineOrderField;
            }
            set
            {
                this.textLineOrderField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool textLineOrderSpecified
        {
            get
            {
                return this.textLineOrderFieldSpecified;
            }
            set
            {
                this.textLineOrderFieldSpecified = value;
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
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum PageTypeImageResolutionUnit
    {

        /// <remarks/>
        PPI,

        /// <remarks/>
        PPCM,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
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

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public partial class MetadataItemType
    {

        private LabelsType[] labelsField;

        private MetadataItemTypeType typeField;

        private bool typeFieldSpecified;

        private string nameField;

        private string valueField;

        private System.DateTime dateField;

        private bool dateFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlElementAttribute("Labels")]
        public LabelsType[] Labels
        {
            get
            {
                return this.labelsField;
            }
            set
            {
                this.labelsField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public MetadataItemTypeType type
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
        public string name
        {
            get
            {
                return this.nameField;
            }
            set
            {
                this.nameField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public string value
        {
            get
            {
                return this.valueField;
            }
            set
            {
                this.valueField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public System.DateTime date
        {
            get
            {
                return this.dateField;
            }
            set
            {
                this.dateField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool dateSpecified
        {
            get
            {
                return this.dateFieldSpecified;
            }
            set
            {
                this.dateFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2018-07-15")]
    public enum MetadataItemTypeType
    {

        /// <remarks/>
        author,

        /// <remarks/>
        imageProperties,

        /// <remarks/>
        processingStep,

        /// <remarks/>
        other,
    }

}
