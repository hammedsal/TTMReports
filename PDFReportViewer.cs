using  System;
using  System.Collections.Generic;
using  System.ComponentModel;
using  System.Diagnostics;
using  System.Linq;
using  System.Text;
using  System.Web;
using  Gizmox.WebGUI.Common;
using  Gizmox.WebGUI.Common.Interfaces;
using  Gizmox.WebGUI.Common.Gateways;
using  Gizmox.WebGUI.Common.Resources;
using  Gizmox.WebGUI.Forms;
using Microsoft.Reporting.WebForms;

namespace Reporting
{
    public partial class PDFReportViewer : HtmlBox, IGatewayComponent
    {
        private string _filename, _mimetype;
        private byte[] _stream;
        public PDFReportViewer()
        {
            InitializeComponent();
            //this.IsWindowless = true;
            this.Expires = -1;
        }

        public PDFReportViewer(string Filename, string MimeType, byte[] Stream)
        {
            InitializeComponent();
            this.Expires = -1;

            _filename = Filename;
            _mimetype = MimeType;
            _stream = Stream;
            this.Resource = Resource;
        }


        public void LocalReport(GatewayResourceHandle Resource, string Filename, string MimeType, byte[] Stream)
        {
            _filename = Filename;
            _mimetype = MimeType;
            _stream = Stream;
            this.Resource = Resource;
            //this.IsWindowless = false;
        }

        public void LocalReport(string Filename, string MimeType, byte[] Stream)
        {
            _filename = Filename;
            _mimetype = MimeType;
            _stream = Stream;
            this.Resource = new GatewayResourceHandle(new GatewayReference(this, Filename));
            //this.IsWindowless = false;
        }

        public byte[] Stream
        {
            get
            {
                return _stream;
            }
            set
            {
                _stream = value;
            }
        }

        void IGatewayComponent.ProcessRequest(IContext objContext, string strAction)
        {
 
            IGatewayHandler objGatewayHandler = ProcessGatewayRequest(objContext.HttpContext, strAction);

            if (objGatewayHandler != null)
            {

                objGatewayHandler.ProcessGatewayRequest(objContext, this);
            }
        }

        protected override IGatewayHandler ProcessGatewayRequest(HttpContext httpContext, string action)
        {
            if (_stream != null)
            {
                httpContext.Response.Clear();
                httpContext.Response.AddHeader("Content-Disposition", "inline; filename=" + _filename);
                httpContext.Response.ContentType = _mimetype;
                httpContext.Response.BinaryWrite(_stream);
                httpContext.Response.Flush();
            }
            return null;
        }
    }
}
