using System;
using System.Collections.Generic;
using System.Text;

namespace ApartmentNotifier.Services
{
    public class BrowserSettings
    {
        public bool Headless { get; set; }
        public int ViewportWidth { get; set; }
        public int ViewportHeight { get; set; }
    }
}
