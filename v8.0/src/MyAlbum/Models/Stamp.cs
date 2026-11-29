using MyAlbum.Utilities;
using PdfSharp.Drawing;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace MyAlbum.Models
{
    internal class Stamp : BaseElement<StampStyle>
    {
        #region Fields
        protected XUnit? _vSpace;
        protected string? _xOffsetRaw;
        protected string? _yOffsetRaw;
        #endregion

        #region Style properties
        public XUnit VSpace
        {
            get => _vSpace ?? Style?.VSpace ?? XUnit.Zero;
            set => _vSpace = value;
        }
        public XUnit XTextOffset { get; set;  }
        public XUnit YTextOffset { get; set;  }
        #endregion

        #region Other properties
        // The stamp has exactly these predefined parts: 1 title, 1 frame, 1 image,
        // 3 insiders (I1/I2/I3) and 3 footers (F1/F2/F3). They are always created,
        // even when their content value is empty.
        public XUnit StampWidth { get; set; }
        public XUnit StampHeight { get; set; }
        public Text Title { get; set; } = new Text();
        public Frame Frame { get; set; } = new Frame();
        public Image Image { get; set; } = new Image();
        public Text I1 { get; set; } = new Text();
        public Text I2 { get; set; } = new Text();
        public Text I3 { get; set; } = new Text();
        public Text F1 { get; set; } = new Text();
        public Text F2 { get; set; } = new Text();
        public Text F3 { get; set; } = new Text();
        public bool HasTitle { get; private set; } = false;
        public bool HasFrame { get; private set; } = false;
        public bool HasImage { get; private set; } = false;
        public bool HasI1 { get; private set; } = false;
        public bool HasI2 { get; private set; } = false;
        public bool HasI3 { get; private set; } = false;
        public bool HasF1 { get; private set; } = false;
        public bool HasF2 { get; private set; } = false;
        public bool HasF3 { get; private set; } = false;
        public Canvas InnerBox { get; } = new();
        // Stamp.cs (properties)
        public List<BaseElement> Decorations { get; } = new();
        #endregion

        #region Constructors
        public Stamp()
        {
            Style = Styles.Stamp.GetStyle("default") ?? new StampStyle();
        }
        #endregion

        #region Override methods
        internal override void ParseXml(XElement xElem)
        {
            Style = Styles.Stamp.GetStyle(xElem.Attribute("style")?.Value) ?? new StampStyle();
            base.ParseXml(xElem);
            if (string.IsNullOrEmpty(Width) || string.IsNullOrEmpty(Height))
            {
                throw new InvalidOperationException(
                    $"A <stamp> element requires both 'width' and 'height' attributes. (Page {PageNo}: {xElem})");
            }

            _vSpace = XmlParser.ParseXUnit(xElem.Attribute("vspace")?.Value);

            // Appearance comes from the stamp STYLE's composition children; the
            // content comes from the <stamp> element attributes. The user-facing
            // style tags are title/frame/image/inside1..3/footer1..3, while the
            // content attributes are title/image/i1..i3/f1..f3.
            foreach (XElement styleElement in Style.ChildElements)
            {
                switch (styleElement.Name.LocalName)
                {
                    case "title":
                        Title.Inherit(this);
                        Title.ParseXml(styleElement);
                        Title.Value = xElem.Attribute("title")?.Value;
                        if (!string.IsNullOrEmpty(Title.Value))
                            HasTitle = true;
                        break;
                    case "frame":
                        HasFrame = true;
                        Frame.Inherit(this);
                        Frame.ParseXml(styleElement);
                        break;
                    case "image":
                        Image.Inherit(this);
                        Image.ParseXml(styleElement);
                        Image.XImg = Image.Load(xElem.Attribute("image")?.Value);
                        if (Image.XImg != null)
                            HasImage = true;
                        break;
                    case "inside1":
                        I1.Inherit(this);
                        I1.ParseXml(styleElement);
                        I1.Value = xElem.Attribute("i1")?.Value;
                        if (!string.IsNullOrEmpty(I1.Value))
                            HasI1 = true;
                        break;
                    case "inside2":
                        I2.Inherit(this);
                        I2.ParseXml(styleElement);
                        I2.Value = xElem.Attribute("i2")?.Value;
                        if (!string.IsNullOrEmpty(I2.Value))
                            HasI2 = true;
                        break;
                    case "inside3":
                        I3.Inherit(this);
                        I3.ParseXml(styleElement);
                        I3.Value = xElem.Attribute("i3")?.Value;
                        if (!string.IsNullOrEmpty(I3.Value))
                            HasI3 = true;
                        break;
                    case "footer1":
                        F1.Inherit(this);
                        F1.ParseXml(styleElement);
                        F1.Value = xElem.Attribute("f1")?.Value;
                        if (!string.IsNullOrEmpty(F1.Value))
                            HasF1 = true;
                        break;
                    case "footer2":
                        F2.Inherit(this);
                        F2.ParseXml(styleElement);
                        F2.Value = xElem.Attribute("f2")?.Value;
                        if (!string.IsNullOrEmpty(F2.Value))
                            HasF2 = true;
                        break;
                    case "footer3":
                        F3.Inherit(this);
                        F3.ParseXml(styleElement);
                        F3.Value = xElem.Attribute("f3")?.Value;
                        if (!string.IsNullOrEmpty(F3.Value))
                            HasF3 = true;
                        break;
                    default:
                        break;
                }
            }

            foreach (XElement xElement in xElem.Elements())
            { 
                switch(xElement.Name.LocalName)
                {
                    case "title":
                        Title.Inherit(this);
                        Title.ParseXml(xElement);
                        Title.Value = xElem.Attribute("title")?.Value;
                        if (!string.IsNullOrEmpty(Title.Value))
                            HasTitle = true;
                        break;
                    case "frame":
                        HasFrame = true;
                        Frame.Inherit(this);
                        Frame.ParseXml(xElement);
                        break;
                    case "image":
                        Image.Inherit(this);
                        Image.ParseXml(xElement);
                        Image.XImg = Image.Load(xElem.Attribute("image")?.Value);
                        if (Image.XImg != null)
                            HasImage = true;
                        break;
                    case "inside1":
                        I1.Inherit(this);
                        I1.ParseXml(xElement);
                        I1.Value = xElem.Attribute("i1")?.Value;
                        if (!string.IsNullOrEmpty(I1.Value))
                            HasI1 = true;
                        break;
                    case "inside2":
                        I2.Inherit(this);
                        I2.ParseXml(xElement);
                        I2.Value = xElem.Attribute("i2")?.Value;
                        if (!string.IsNullOrEmpty(I2.Value))
                            HasI2 = true;
                        break;
                    case "inside3":
                        I3.Inherit(this);
                        I3.ParseXml(xElement);
                        I3.Value = xElem.Attribute("i3")?.Value;
                        if (!string.IsNullOrEmpty(I3.Value))
                            HasI3 = true;
                        break;
                    case "footer1":
                        F1.Inherit(this);
                        F1.ParseXml(xElement);
                        F1.Value = xElem.Attribute("f1")?.Value;
                        if (!string.IsNullOrEmpty(F1.Value))
                            HasF1 = true;
                        break;
                    case "footer2":
                        F2.Inherit(this);
                        F2.ParseXml(xElement);
                        F2.Value = xElem.Attribute("f2")?.Value;
                        if (!string.IsNullOrEmpty(F2.Value))
                            HasF2 = true;
                        break;
                    case "footer3":
                        F3.Inherit(this);
                        F3.ParseXml(xElement);
                        F3.Value = xElem.Attribute("f3")?.Value;
                        if (!string.IsNullOrEmpty(F3.Value))
                            HasF3 = true;
                        break;
                    case "line":
                        Line line = new Line();
                        line.Inherit(this);
                        line.ParseXml(xElement);
                        Decorations.Add(line);
                        break;
                    case "rect":
                        Rect rect = new Rect();
                        rect.Inherit(this);
                        rect.ParseXml(xElement);
                        Decorations.Add(rect);
                        break;
                    case "text-offset":
                        _xOffsetRaw = xElement.Attribute("x")?.Value;
                        _yOffsetRaw = xElement.Attribute("y")?.Value;
                        break;

                    default:
                        break;
                }
            }
        }

        internal override void Calculate(XGraphics gfx, Canvas parentCanvas)
        {
            base.Calculate(gfx, parentCanvas);

            StampWidth = XmlParser.ParseXUnit(Width) ?? XUnit.Zero;
            StampHeight = XmlParser.ParseXUnit(Height) ?? XUnit.Zero;
            if (StampWidth < XUnit.Zero || StampHeight < XUnit.Zero)
            {
                throw new InvalidOperationException(
                    $"Invalid 'width' and 'height' attributes. (Page {PageNo})");
            }

            // Starts with Frame to have the total width.
            #region Frame
            if (HasFrame)
            {

                Frame.CalculateThickness();

                Frame.X = XUnit.Zero;
                Frame.Y = XUnit.Zero;   // to be overwritten after calculating Title
                Frame.W = Frame.MarginLeft + StampWidth + Frame.MarginRight;
                Frame.H = Frame.MarginTop + StampHeight + Frame.MarginBottom;

                if (Frame.Alignment == FrameAlignment.Outside)
                {
                    Frame.W += Frame.WidthLeft + Frame.WidthRight;
                    Frame.H += Frame.WidthTop + Frame.WidthBottom;
                }
            }
            else
            {
                Frame.X = XUnit.Zero;
                Frame.Y = XUnit.Zero;   // to be overwritten after calculating Title
                Frame.W = StampWidth;
                Frame.H = StampHeight;
            }

            #endregion
            this.Canvas.W = Frame.W;

            // Calculate Title
            #region Tiltle
            if (HasTitle)
            {
                Title.Calculate(gfx, Canvas);
                Title.X = (Frame.W - Title.W) / 2;
                Title.Y = Title.MarginTop;
            }
            else
            {
                Title.X = Title.Y = Title.W = Title.H = XUnit.Zero;
            }
            #endregion

            // Move frame lower, under the title.
            this.Canvas.Y += Title.H > XUnit.Zero
                ? Title.H + Title.MarginTop + Title.MarginBottom + VSpace
                : XUnit.Zero;
            Frame.Y = Canvas.Y;

            // Calculate the InnerBox (physical stamp rectangle)
            #region InnerBox
            InnerBox.W = StampWidth;
            InnerBox.H = StampHeight;
            InnerBox.X = Frame.X;
            InnerBox.Y = Frame.Y;

            if (HasFrame)
            {
                InnerBox.X += (Frame.W - InnerBox.W) / 2;
                InnerBox.Y += (Frame.H - InnerBox.H) / 2;
            }
            //InnerBox.X = Frame.X + (Frame.W - InnerBox.W) / 2;
            //InnerBox.Y = Frame.Y + (Frame.H - InnerBox.H) / 2;
            #endregion

            // Calculate the inner text offset relative to the center of the InnerBox.
            if (!string.IsNullOrEmpty(_xOffsetRaw))
                XTextOffset = CalculateMeasure(_xOffsetRaw, InnerBox.W);
            if (!string.IsNullOrEmpty(_yOffsetRaw))
                YTextOffset = CalculateMeasure(_yOffsetRaw, InnerBox.H);

            // Calculate Inside text (I1, I2, I3)
            #region Inside
            if (HasI1)
            {
                I1.Calculate(gfx, Canvas);
                I1.X = (Frame.W - I1.W) / 2 + XTextOffset;
            }
            else
            {
                I1.X = I1.Y = I1.W = I1.H = XUnit.Zero;
            }
            if (HasI2)
            {
                I2.Calculate(gfx, Canvas);
                I2.X = (Frame.W - I2.W) / 2 + XTextOffset;
            }
            else
            {
                I2.X = I2.Y = I2.W = I2.H = XUnit.Zero;
            }
            if (HasI3)
            {
                I3.Calculate(gfx, Canvas);
                I3.X = (Frame.W - I3.W) / 2 + XTextOffset;
            }
            else
            {
                I3.X = I3.Y = I3.W = I3.H = XUnit.Zero;
            }
            //I1.Calculate(gfx, Canvas);
            //I2.Calculate(gfx, Canvas);
            //I3.Calculate(gfx, Canvas);

            //I1.X = (Frame.W - I1.W) / 2;
            //I2.X = (Frame.W - I2.W) / 2;
            //I3.X = (Frame.W - I3.W) / 2;
            //I1.X += XTextOffset;
            //I2.X += XTextOffset;
            //I3.X += XTextOffset;

            //XUnit insiderHeight =
            //    (string.IsNullOrEmpty(I1.Value) ? XUnit.Zero : I1.H + VSpace)
            //    + (string.IsNullOrEmpty(I2.Value) ? XUnit.Zero : I2.H + VSpace)
            //    + (string.IsNullOrEmpty(I3.Value) ? XUnit.Zero : I3.H + VSpace);
            XUnit insiderHeight =
                (I1.H > XUnit.Zero ? I1.H + VSpace : XUnit.Zero)
                + (I2.H > XUnit.Zero ? I2.H + VSpace : XUnit.Zero)
                + (I3.H > XUnit.Zero ? I3.H + VSpace : XUnit.Zero);
            insiderHeight -= insiderHeight > XUnit.Zero ? VSpace : XUnit.Zero;

            if (HasI1)
            {
                I1.Y = Frame.Y + (Frame.H - insiderHeight) / 2;
            }
            if (HasI2)
            {
                I2.Y = I1.H > XUnit.Zero ? I1.Y + I1.H + VSpace : I1.Y;
            }
            if (HasI3)
            {
                I3.Y = I2.H > XUnit.Zero ? I2.Y + I2.H + VSpace : I2.Y;
            }
            //I1.Y = Frame.Y + (Frame.H - insiderHeight) / 2;
            //I2.Y = I1.H > XUnit.Zero ? I1.Y + I1.H + VSpace : I1.Y;
            //I3.Y = I2.H > XUnit.Zero ? I2.Y + I2.H + VSpace : I2.Y;
            I1.Y += YTextOffset;
            I2.Y += YTextOffset;
            I3.Y += YTextOffset;
            #endregion

            // Calculate Image
            #region Image
            if (HasImage)
            {
                //Image.Calculate(gfx, new Canvas(XUnit.Zero, XUnit.Zero, StampWidth, StampHeight));
                Image.Calculate(gfx, InnerBox);
                Image.MarginLeft = Image.MarginRight = StampWidth * 0.1;
                Image.MarginTop = Image.MarginBottom = StampHeight * 0.1;

                //Image.W = StampWidth;
                //Image.H = StampHeight;
                //Image.X = Frame.X + (Frame.W - Image.W) / 2; 
                //Image.Y = Frame.Y + (Frame.H - Image.H) / 2;
                Image.W = InnerBox.W;
                Image.H = InnerBox.H;
                Image.X = InnerBox.X;
                Image.Y = InnerBox.Y;

                Image.Canvas.X = Image.X + Image.MarginLeft;
                Image.Canvas.Y = Image.Y + Image.MarginTop;
                Image.Canvas.W = Image.W - (Image.MarginLeft + Image.MarginRight);
                Image.Canvas.H = Image.H - (Image.MarginTop + Image.MarginBottom);
            }
            else
            {
                Image.X = Image.Y = Image.W = Image.H = XUnit.Zero;
            }
            #endregion

            // Calculate Decorations
            #region Decorations 
            foreach (var element in Decorations)
            {
                element.Calculate(gfx, InnerBox);
                element.X += InnerBox.X;
                element.Y += InnerBox.Y;
            }
            #endregion

            // Move the y pointer down under the frame
            this.Canvas.Y += Frame.H;

            // Calculate Footers (F1, F2, F3)
            #region Footer
            if (HasF1)
            {
                F1.Calculate(gfx, Canvas);
                F1.X = XUnit.Zero;
            }
            else
            {
                F1.X = F1.Y = F1.W = F1.H = XUnit.Zero;
            }
            if(HasF2)
            {
                F2.Calculate(gfx, Canvas);
                F2.X = (Frame.W - F2.W) / 2;
            }
            else
            {
                F2.X = F2.Y = F2.W = F2.H = XUnit.Zero;
            }
            if(HasF3)
            {
                F3.Calculate(gfx, Canvas);
                F3.X = Frame.W - F3.W;
            }
            else
            {
                F3.X = F3.Y = F3.W = F3.H = XUnit.Zero;
            }

            //F1.Calculate(gfx, Canvas);
            //F2.Calculate(gfx, Canvas);
            //F3.Calculate(gfx, Canvas);

            //F1.X = XUnit.Zero;
            //F2.X = (Frame.W - F2.W) / 2; 
            //F3.X = Frame.W - F3.W;

            XUnit footerHeight = XUnit.FromPoint(Math.Max(F1.H.Point, Math.Max(F2.H.Point, F3.H.Point)));

            F1.Y = F2.Y = F3.Y = footerHeight > XUnit.Zero
                ? Canvas.Y + VSpace
                : XUnit.Zero;
            #endregion
            this.Canvas.Y += footerHeight > XUnit.Zero
                ? VSpace + footerHeight
                : XUnit.Zero;

            this.H = Canvas.Y;
            this.W = Canvas.W;
            TopAlign = Frame.Y;
            MiddleAlign = Frame.Y + Frame.H / 2;
            BottomAlign = Frame.Y + Frame.H;
        }

        internal override void Draw(XGraphics gfx)
        {
            base.Draw(gfx);

            // Frame first so the content is drawn on top of it.
            if(HasTitle)
                DrawElement(gfx, Title);
            if (HasFrame)
                DrawElement(gfx, Frame);
            if (HasI1)
                DrawElement(gfx, I1);
            if (HasI2)
                DrawElement(gfx, I2);
            if (HasI3)
                DrawElement(gfx, I3);
            if (HasImage)
                DrawElement(gfx, Image);
            if (HasF1)
                DrawElement(gfx, F1);
            if (HasF2)
                DrawElement(gfx, F2);
            if (HasF3)
                DrawElement(gfx, F3);

            #region Decorations 
            foreach (var element in Decorations)
            {
                DrawElement(gfx, element);
            }
            #endregion

            //XUnit over = XUnit.FromMillimeter(2);

            //XPen dottedPen = new XPen(XColors.Red, 0.5)
            //{
            //    DashStyle = XDashStyle.Dash
            //};

            //gfx.DrawLine(dottedPen, -over.Point, TopAlign.Point, (W + over).Point, TopAlign.Point);
            //gfx.DrawLine(dottedPen, -over.Point, MiddleAlign.Point, (W + over).Point, MiddleAlign.Point);
            //gfx.DrawLine(dottedPen, -over.Point, BottomAlign.Point, (W + over).Point, BottomAlign.Point);
        }
        #endregion
    }
}
