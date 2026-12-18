using MyAlbum.Utilities;
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace MyAlbum.Models
{
    internal class Row : BaseElement<RowStyle>
    {
        #region Fields
        protected Alignment? _align;
        protected VerticalAlignment? _vAlign;
        protected SpacingMode? _spacingMode;
        protected XUnit? _space;
        #endregion

        #region Style properties
        public Alignment Align 
        { 
            get => _align ?? Style.Align ?? Alignment.Center; 
            set => _align = value; 
        }
        public VerticalAlignment VAlign 
        { 
            get => _vAlign ?? Style.VAlign ?? VerticalAlignment.Top; 
            set => _vAlign = value; 
        }
        public SpacingMode SpacingMode 
        { 
            get => _spacingMode ?? Style.SpacingMode ?? SpacingMode.FS; 
            set => _spacingMode = value; 
        }
        public XUnit Space 
        { 
            get => _space ?? Style.Space ?? XUnit.Zero;
            set => _space = value;
        }
        #endregion

        #region Other properties
        public List<BaseElement> Elements { get; set; }
        #endregion

        #region Constructors
        public Row()
        {
            Style = Styles.Row.GetStyle("default") ?? new RowStyle();
            Elements = new List<BaseElement>();

            //this.H = XUnit.FromMillimeter(20);
            this.H = XUnit.Zero;
        }
        #endregion

        #region Override methods
        internal override void ParseXml(XElement xElem)
        {
            base.ParseXml(xElem);
            Width = "100%";
            Style = Styles.Row.GetStyle(xElem.Attribute("style")?.Value);

            _align = XmlParser.ParseAlignment(xElem.Attribute("align")?.Value);
            _vAlign = XmlParser.ParseVerticalAlignment(xElem.Attribute("valign")?.Value);
            _spacingMode = XmlParser.ParseSpacingMode(xElem.Attribute("spacing-mode")?.Value);
            _space = XmlParser.ParseXUnit(xElem.Attribute("space")?.Value);
            _rotate = XmlParser.ParseBool(xElem.Attribute("rotate")?.Value);

            // Then parse page-specific elements
            foreach (XElement xInnerElem in xElem.Elements())
            {
                var inner = CreateElement(xInnerElem.Name.LocalName);
                if (inner != null)
                {
                    inner.Inherit(this);
                    inner.ParseXml(xInnerElem);
                    Elements.Add(inner);
                }
            }
        }
        internal override void Calculate(XGraphics gfx, Canvas parentCanvas)
        {
            base.Calculate(gfx, parentCanvas);

            if (Rotate)
            {
                W = parentCanvas.H - (MarginLeft + MarginRight);
                this.Canvas = new Canvas
                {
                    X = MarginLeft,
                    Y = MarginTop,
                    W = W - (MarginLeft + MarginRight),
                    H = H - (MarginTop + MarginBottom)
                };
            }

            /*
             * contentWidth is the total width af all elements except spaces (shims).
             * shimWidth is the width of all the Space elements.
             */
            XUnit topHeight = XUnit.Zero,
                bottomHeight = XUnit.Zero,
                elementsWidth = XUnit.Zero;
                //spaceElementsWidth = XUnit.Zero;

            Column? stretchedColumn = null;
            int nonSpaceElementCount = 0;
            BaseElement lastNonSpaceElement = null;

            // Loop through elements and measure different things
            foreach (var element in Elements)
            {
                // Calculate() all elements except for the "stretched" column - stretched column is still to have "Width" assigned.
                // Measure the total width of those elements so we'll know how much to stretch the remaining column    
                if (element is Column && string.IsNullOrWhiteSpace(element.Width))
                {
                    if (stretchedColumn != null)
                        throw new InvalidOperationException("Only one column can be stretched in a row.\nThe rest must have an explicit, non-empty, width attribute");
                    stretchedColumn = (Column)element;
                }
                else
                { 
                    element.Calculate(gfx, Canvas);
                    elementsWidth += element.W;
                }

                // Count all the non-space elements. 
                // This will be used to calculate the number of gaps between the content elements.
                // Space is just added space. It is not wrapped in gaps.
                if (!(element is Space))
                {
                    lastNonSpaceElement = element;
                    nonSpaceElementCount++;
                }
            } 
            
            // Stretch the remaining column.
            if (stretchedColumn != null)
            {
                // If FS, substract the gaps from remaining width, then stretch.
                // If JS or ES, assume gaps will be zero and stretch the column as much as possible.
                XUnit spacesWidth = (SpacingMode == SpacingMode.FS)
                    ? XUnit.FromPoint((nonSpaceElementCount - 1) * Space.Point)
                    : XUnit.Zero;

                stretchedColumn.Width = (Canvas.W - elementsWidth - spacesWidth).Millimeter.ToString();
                stretchedColumn.Calculate(gfx, Canvas);
                elementsWidth += stretchedColumn.W;
            }
            
            // Vertical alignment
            foreach (var element in Elements)
            {                
                switch (VAlign)
                {
                    case VerticalAlignment.Top:
                        TopAlign = XUnit.FromPoint(Math.Max(TopAlign.Point, element.TopAlign.Point));
                        topHeight = XUnit.FromPoint(Math.Max(topHeight.Point, (element.TopAlign).Point));
                        bottomHeight = XUnit.FromPoint(Math.Max(bottomHeight.Point, (element.H - element.TopAlign).Point));
                        break;
                    case VerticalAlignment.Center:
                        MiddleAlign = XUnit.FromPoint(Math.Max(MiddleAlign.Point, element.MiddleAlign.Point));
                        topHeight = XUnit.FromPoint(Math.Max(topHeight.Point, (element.MiddleAlign).Point));
                        bottomHeight = XUnit.FromPoint(Math.Max(bottomHeight.Point, (element.H - element.MiddleAlign).Point));
                        break;
                    case VerticalAlignment.Bottom:
                        BottomAlign = XUnit.FromPoint(Math.Max(BottomAlign.Point, element.BottomAlign.Point));
                        topHeight = XUnit.FromPoint(Math.Max(topHeight.Point, (element.BottomAlign).Point));
                        bottomHeight = XUnit.FromPoint(Math.Max(bottomHeight.Point, (element.H - element.BottomAlign).Point));
                        break;
                    default:
                        break;
                }
            }
            this.H = topHeight + bottomHeight + MarginTop + MarginBottom;

            // Horizontal alignment
            // Calculate the position of the elements based on the row's alignment and spacing mode
            #region Vertical Alignment
            foreach (BaseElement element in Elements)
            {
                switch (VAlign)
                {
                    case VerticalAlignment.Top:
                        element.Y = Y + MarginTop + TopAlign - element.TopAlign;
                        break;
                    case VerticalAlignment.Center:
                        element.Y = Y + MarginTop + MiddleAlign - element.MiddleAlign;
                        break;
                    case VerticalAlignment.Bottom:
                        element.Y = Y + MarginTop + BottomAlign - element.BottomAlign;
                        break;
                    default:
                        break;
                }
            }
            #endregion

            #region Horizontal Alignment
            XUnit leadWidth = XUnit.Zero;

            switch (SpacingMode)
            {   
                case SpacingMode.FS:
                    XUnit spacesWidth = XUnit.FromPoint((nonSpaceElementCount - 1) * Space.Point);
                    leadWidth = Align switch
                    {
                        Alignment.Left => XUnit.Zero,
                        Alignment.Center => (Canvas.W - elementsWidth - spacesWidth) / 2,
                        Alignment.Right => (Canvas.W - elementsWidth - spacesWidth),
                        _ => (Canvas.W - elementsWidth - spacesWidth) / 2,
                    };
                    break;
                case SpacingMode.ES:
                    leadWidth = Space = 
                        XUnit.FromPoint( (Canvas.W - elementsWidth).Point / 
                            (nonSpaceElementCount + 1) );
                    break;
                case SpacingMode.JS:
                    leadWidth = nonSpaceElementCount > 1 
                        ? XUnit.Zero 
                        : Align switch
                        {
                            Alignment.Left => XUnit.Zero,
                            Alignment.Center => (Canvas.W - elementsWidth) / 2,
                            Alignment.Right => (Canvas.W - elementsWidth),
                            _ => (Canvas.W - elementsWidth) / 2,
                        };
                    Space = nonSpaceElementCount > 1 
                        ? XUnit.FromPoint((Canvas.W - elementsWidth).Point / 
                            (nonSpaceElementCount - 1)) 
                        : XUnit.Zero;
                    break;
                default:
                    break;
            }
            foreach (BaseElement element in Elements)
            {
                element.X = leadWidth;
                if (element == lastNonSpaceElement)
                    leadWidth += element.W;
                else
                    leadWidth += element.W + (element is Space ? XUnit.Zero : Space);
            }

            //if (Elements.Count == 1)
            //{
            //    switch (Align)
            //    {
            //        case Alignment.Left:
            //            //Elements[0].X = Canvas.X;
            //            Elements[0].X = XUnit.Zero;
            //            break;
            //        case Alignment.Center:
            //            //Elements[0].X = Canvas.X + (Canvas.W - Elements[0].W) / 2;
            //            Elements[0].X = (Canvas.W - Elements[0].W) / 2;
            //            break;
            //        case Alignment.Right:
            //            //Elements[0].X = Canvas.X + Canvas.W - Elements[0].W;
            //            Elements[0].X = Canvas.W - Elements[0].W;
            //            break;
            //        default:
            //            break;
            //    }
            //}

            //XUnit xPos;//, yPos;
            //XUnit contentWidth = XUnit.Zero;
            //int elementCount = 0;
            //switch (SpacingMode)
            //{
            //    case SpacingMode.FS:
            //        foreach (BaseElement element in Elements)
            //        {
            //            contentWidth += element.W;
            //            elementCount++;
            //        }

            //        contentWidth += (elementCount - 1) * Space;

            //        xPos = Canvas.X + (Canvas.W - contentWidth) / 2;

            //        foreach (BaseElement element in Elements)
            //        {
            //            element.X = xPos;
            //            xPos += element.W + Space;
            //        }
            //        break;
            //    case SpacingMode.ES:
            //        foreach (BaseElement element in Elements)
            //        {
            //            contentWidth += element.W;
            //            elementCount++;
            //        }

            //        Space = (Canvas.W - contentWidth) / (elementCount + 1);

            //        xPos = Canvas.X + Space;

            //        foreach (BaseElement element in Elements)
            //        {
            //            element.X = xPos;
            //            xPos += element.W + Space;
            //        }
            //        break;
            //    case SpacingMode.JS:
            //        if (Elements.Count == 1)
            //        {
            //            Elements[0].X = Canvas.X + (Canvas.W - Elements[0].W) / 2;
            //            break;
            //        }
            //        else
            //        {
            //            foreach (BaseElement element in Elements)
            //            {
            //                contentWidth += element.W;
            //                elementCount++;
            //            }

            //            Space = elementCount > 1 ? (Canvas.W - contentWidth) / (elementCount - 1) : 1;

            //            xPos = Canvas.X;

            //            foreach (BaseElement element in Elements)
            //            {
            //                element.X = xPos;
            //                xPos += element.W + Space;
            //            }
            //        }
            //        break;
            //}
            #endregion


        }
        internal override void Draw(XGraphics gfx)
        {
            base.Draw(gfx);

            // Draw the row's elements.
            foreach (BaseElement element in Elements)
            {
                DrawElement(gfx, element);
            }
        }
        #endregion
    }
}
