using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Transpro.PAGE.PAGE2009
{


    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    [System.Xml.Serialization.XmlRootAttribute("PcGts", Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16", IsNullable = false)]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class UnknownRegionType
    {

        private PointType[] coordsField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class PointType
    {

        private int xField;

        private int yField;

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int x
        {
            get
            {
                return this.xField;
            }
            set
            {
                this.xField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlAttributeAttribute()]
        public int y
        {
            get
            {
                return this.yField;
            }
            set
            {
                this.yField = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class FrameRegionType
    {

        private PointType[] coordsField;

        private object[] itemsField;

        private string idField;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool borderPresentField;

        private bool borderPresentFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
        [System.Xml.Serialization.XmlElementAttribute("ChartRegion", typeof(ChartRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("FrameRegion", typeof(FrameRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("GraphicRegion", typeof(GraphicRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ImageRegion", typeof(ImageRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("LineDrawingRegion", typeof(LineDrawingRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("MathsRegion", typeof(MathsRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("NoiseRegion", typeof(NoiseRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("SeparatorRegion", typeof(SeparatorRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TableRegion", typeof(TableRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TextRegion", typeof(TextRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("UnknownRegion", typeof(UnknownRegionType))]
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
        public bool borderPresent
        {
            get
            {
                return this.borderPresentField;
            }
            set
            {
                this.borderPresentField = value;
            }
        }

        /// <remarks/>
        [System.Xml.Serialization.XmlIgnoreAttribute()]
        public bool borderPresentSpecified
        {
            get
            {
                return this.borderPresentFieldSpecified;
            }
            set
            {
                this.borderPresentFieldSpecified = value;
            }
        }
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class ChartRegionType
    {

        private PointType[] coordsField;

        private string idField;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class GraphicRegionType
    {

        private PointType[] coordsField;

        private string idField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private GraphicsTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private int numColoursField;

        private bool numColoursFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public enum GraphicsTypeSimpleType
    {

        /// <remarks/>
        logo,

        /// <remarks/>
        letterhead,

        /// <remarks/>
        [System.Xml.Serialization.XmlEnumAttribute("handwritten-annotation")]
        handwrittenannotation,

        /// <remarks/>
        stamp,

        /// <remarks/>
        signature,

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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class ImageRegionType
    {

        private PointType[] coordsField;

        private string idField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourDepthSimpleType colourDepthField;

        private bool colourDepthFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public enum ColourDepthSimpleType
    {

        /// <remarks/>
        bilevel,

        /// <remarks/>
        greyscale,

        /// <remarks/>
        colour,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class LineDrawingRegionType
    {

        private PointType[] coordsField;

        private string idField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType penColourField;

        private bool penColourFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool embTextField;

        private bool embTextFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class MathsRegionType
    {

        private PointType[] coordsField;

        private string idField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class NoiseRegionType
    {

        private PointType[] coordsField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class SeparatorRegionType
    {

        private PointType[] coordsField;

        private string idField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private ColourSimpleType colourField;

        private bool colourFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class TableRegionType
    {

        private PointType[] coordsField;

        private string idField;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class TextRegionType
    {

        private PointType[] coordsField;

        private TextLineType[] textLineField;

        private TextEquivType textEquivField;

        private string idField;

        private float orientationField;

        private bool orientationFieldSpecified;

        private TextTypeSimpleType typeField;

        private bool typeFieldSpecified;

        private ColourSimpleType textColourField;

        private bool textColourFieldSpecified;

        private ColourSimpleType bgColourField;

        private bool bgColourFieldSpecified;

        private bool reverseVideoField;

        private bool reverseVideoFieldSpecified;

        private float fontSizeField;

        private bool fontSizeFieldSpecified;

        private int leadingField;

        private bool leadingFieldSpecified;

        private int kerningField;

        private bool kerningFieldSpecified;

        private ReadingDirectionSimpleType readingDirectionField;

        private bool readingDirectionFieldSpecified;

        private float readingOrientationField;

        private bool readingOrientationFieldSpecified;

        private bool indentedField;

        private bool indentedFieldSpecified;

        private LanguageSimpleType primaryLanguageField;

        private bool primaryLanguageFieldSpecified;

        private LanguageSimpleType secondaryLanguageField;

        private bool secondaryLanguageFieldSpecified;

        private ScriptSimpleType primaryScriptField;

        private bool primaryScriptFieldSpecified;

        private ScriptSimpleType secondaryScriptField;

        private bool secondaryScriptFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class TextLineType
    {

        private PointType[] coordsField;

        private WordType[] wordField;

        private TextEquivType textEquivField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class WordType
    {

        private PointType[] coordsField;

        private GlyphType[] glyphField;

        private TextEquivType textEquivField;

        private string idField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class GlyphType
    {

        private PointType[] coordsField;

        private TextEquivType textEquivField;

        private string idField;

        private bool ligatureField;

        private bool ligatureFieldSpecified;

        private bool symbolField;

        private bool symbolFieldSpecified;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class TextEquivType
    {

        private string plainTextField;

        private string unicodeField;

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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public enum LanguageSimpleType
    {

        /// <remarks/>
        Afrikaans,

        /// <remarks/>
        Albanian,

        /// <remarks/>
        Amharic,

        /// <remarks/>
        Arabic,

        /// <remarks/>
        Basque,

        /// <remarks/>
        Bengali,

        /// <remarks/>
        Bulgarian,

        /// <remarks/>
        Cambodian,

        /// <remarks/>
        Cantonese,

        /// <remarks/>
        Chinese,

        /// <remarks/>
        Czech,

        /// <remarks/>
        Danish,

        /// <remarks/>
        Dutch,

        /// <remarks/>
        English,

        /// <remarks/>
        Estonian,

        /// <remarks/>
        Finnish,

        /// <remarks/>
        French,

        /// <remarks/>
        German,

        /// <remarks/>
        Greek,

        /// <remarks/>
        Gujarati,

        /// <remarks/>
        Hebrew,

        /// <remarks/>
        Hindi,

        /// <remarks/>
        Hungarian,

        /// <remarks/>
        Icelandic,

        /// <remarks/>
        Gaelic,

        /// <remarks/>
        Italian,

        /// <remarks/>
        Japanese,

        /// <remarks/>
        Korean,

        /// <remarks/>
        Latin,

        /// <remarks/>
        Latvian,

        /// <remarks/>
        Malay,

        /// <remarks/>
        Norwegian,

        /// <remarks/>
        Polish,

        /// <remarks/>
        Portuguese,

        /// <remarks/>
        Punjabi,

        /// <remarks/>
        Russian,

        /// <remarks/>
        Spanish,

        /// <remarks/>
        Swedish,

        /// <remarks/>
        Thai,

        /// <remarks/>
        Turkish,

        /// <remarks/>
        Urdu,

        /// <remarks/>
        Welsh,

        /// <remarks/>
        other,
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class LayerType
    {

        private RegionRefType[] regionRefField;

        private string idField;

        private int zIndexField;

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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class UnorderedGroupType
    {

        private object[] itemsField;

        private string idField;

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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class OrderedGroupType
    {

        private object[] itemsField;

        private string idField;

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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class OrderedGroupIndexedType
    {

        private object[] itemsField;

        private string idField;

        private int indexField;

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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class UnorderedGroupIndexedType
    {

        private object[] itemsField;

        private string idField;

        private int indexField;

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
    }

    /// <remarks/>
    [System.CodeDom.Compiler.GeneratedCodeAttribute("xsd", "4.6.1055.0")]
    [System.SerializableAttribute()]
    [System.Diagnostics.DebuggerStepThroughAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class PrintSpaceType
    {

        private PointType[] coordsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class BorderType
    {

        private PointType[] coordsField;

        /// <remarks/>
        [System.Xml.Serialization.XmlArrayItemAttribute("Point", IsNullable = false)]
        public PointType[] Coords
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
    [System.Xml.Serialization.XmlTypeAttribute(Namespace = "http://schema.primaresearch.org/PAGE/gts/pagecontent/2009-03-16")]
    public partial class PageType
    {

        private BorderType borderField;

        private PrintSpaceType printSpaceField;

        private object[] readingOrderField;

        private LayersType layersField;

        private object[] itemsField;

        private string imageFilenameField;

        private int imageWidthField;

        private int imageHeightField;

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
        [System.Xml.Serialization.XmlArrayItemAttribute("OrderedGroup", typeof(OrderedGroupType), IsNullable = false)]
        [System.Xml.Serialization.XmlArrayItemAttribute("RegionRef", typeof(RegionRefType), IsNullable = false)]
        [System.Xml.Serialization.XmlArrayItemAttribute("UnorderedGroup", typeof(UnorderedGroupType), IsNullable = false)]
        public object[] ReadingOrder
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
        [System.Xml.Serialization.XmlElementAttribute("ChartRegion", typeof(ChartRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("FrameRegion", typeof(FrameRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("GraphicRegion", typeof(GraphicRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("ImageRegion", typeof(ImageRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("LineDrawingRegion", typeof(LineDrawingRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("MathsRegion", typeof(MathsRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("NoiseRegion", typeof(NoiseRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("SeparatorRegion", typeof(SeparatorRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TableRegion", typeof(TableRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("TextRegion", typeof(TextRegionType))]
        [System.Xml.Serialization.XmlElementAttribute("UnknownRegion", typeof(UnknownRegionType))]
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
    }
}
