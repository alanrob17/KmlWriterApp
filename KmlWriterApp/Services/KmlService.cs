using KmlWriterApp.Models;
using KmlWriterApp.Repositories;
using KmlWriterApp.Services.Output;
using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace KmlWriterApp.Services
{
    public class KmlService
    {
        private readonly IOutputService _output;

        public KmlService(IOutputService output)
        {
            _output = output;
        }

        // Overload that accepts a date range. Filters the provided locations by RealTime and
        // delegates to the primary GenerateKmlFileAsync for file creation.
        public async Task GenerateKmlFileAsync(IEnumerable<Location> locations, DateTime startDate, DateTime endDate)
        {
            var filtered = locations.Where(l => l.RealTime >= startDate && l.RealTime <= endDate);

            await _output.WriteLineAsync($"{startDate} to {endDate}");

            await GenerateKmlFileAsync(filtered);
        }

        public async Task GenerateKmlFileAsync(IEnumerable<Location> locations)
        {
            var kmlFilePath = Environment.CurrentDirectory;

            // Testing only
            foreach (var location in locations)
            {
                var country = location.Country ?? "Unknown";
                await _output.WriteLineAsync($"Id: {location.LocationId}, Date: {location.RealTime} Country: {country} -- {location.Latitude} - {location.Longitude}");
            }
        }

        public static async Task<string> CreateKmlFile(string kmlFilePath)
        {
            XDocument kmlDocument = XDocument.Load(kmlFilePath);

            XNamespace kmlNamespace = "http://www.opengis.net/kml/2.2";
            XNamespace mwmNamespace = "https://omaps.app";

            var placemarks = kmlDocument.Descendants(kmlNamespace + "Placemark");

            foreach (var placemark in placemarks)
            {
                var nameElement = placemark.Element(kmlNamespace + "name");

                var descriptionElement = placemark.Element(kmlNamespace + "description");

                if (nameElement != null && descriptionElement != null)
                {
                    string nameValue = nameElement.Value;

                    string descriptionValue = descriptionElement.Value;

                    descriptionValue = StripTrailingPeriod(descriptionValue);

                    nameElement.Value = descriptionValue;
                    descriptionElement.Value = nameValue;
                }

                var extendedDataElement = placemark.Element(kmlNamespace + "ExtendedData");
                if (extendedDataElement != null)
                {
                    var mwmNameElement = extendedDataElement.Element(mwmNamespace + "name")?.Element(mwmNamespace + "lang");
                    var mwmDescriptionElement = extendedDataElement.Element(mwmNamespace + "description")?.Element(mwmNamespace + "lang");
                    var mwmCustomNameElement = extendedDataElement.Element(mwmNamespace + "customName")?.Element(mwmNamespace + "lang");

                    if (mwmNameElement != null && mwmDescriptionElement != null && mwmCustomNameElement != null)
                    {
                        string mwmNameValue = mwmNameElement.Value;
                        string mwmDescriptionValue = mwmDescriptionElement.Value;
                        string mwmCustomNameValue = mwmCustomNameElement.Value;

                        mwmDescriptionValue = StripTrailingPeriod(mwmDescriptionValue);

                        mwmNameElement.Value = mwmDescriptionValue;
                        mwmDescriptionElement.Value = mwmNameValue;
                        mwmCustomNameElement.Value = mwmDescriptionValue;
                    }
                }
            }

            string newKmlFilePath = $"{Environment.CurrentDirectory}\\Tasmania-2025-New.kml";
            kmlDocument.Save(newKmlFilePath);

            return "KML file with swapped name and description values has been saved successfully!";
        }

        private static string StripTrailingPeriod(string value)
        {
            if (value.EndsWith("."))
            {
                value = value.Substring(0, value.Length - 1);
            }
            return value;
        }

        //public static List<string> CheckKml(string kmlFilePath)
        //{
        //    XDocument kmlDocument = XDocument.Load(kmlFilePath);

        //    // Define the KML namespace
        //    XNamespace kmlNamespace = "http://www.opengis.net/kml/2.2";

        //    // Find all Placemark elements
        //    var placemarks = kmlDocument.Descendants(kmlNamespace + "Placemark");

        //    List<string> badPlacemarks = new List<string>();

        //    // Traverse through each Placemark and check for the absence of a <description> element
        //    foreach (var placemark in placemarks)
        //    {
        //        var descriptionElement = placemark.Element(kmlNamespace + "description");

        //        if (descriptionElement == null)
        //        {
        //            var nameElement = placemark.Element(kmlNamespace + "name");
        //            string name = nameElement?.Value ?? "Unnamed Placemark";

        //            badPlacemarks.Add($"Placemark without description: {name}");
        //        }
        //    }

        //    return badPlacemarks;
        //}        //public static List<string> CheckKml(string kmlFilePath)
        //{
        //    XDocument kmlDocument = XDocument.Load(kmlFilePath);

        //    // Define the KML namespace
        //    XNamespace kmlNamespace = "http://www.opengis.net/kml/2.2";

        //    // Find all Placemark elements
        //    var placemarks = kmlDocument.Descendants(kmlNamespace + "Placemark");

        //    List<string> badPlacemarks = new List<string>();

        //    // Traverse through each Placemark and check for the absence of a <description> element
        //    foreach (var placemark in placemarks)
        //    {
        //        var descriptionElement = placemark.Element(kmlNamespace + "description");

        //        if (descriptionElement == null)
        //        {
        //            var nameElement = placemark.Element(kmlNamespace + "name");
        //            string name = nameElement?.Value ?? "Unnamed Placemark";

        //            badPlacemarks.Add($"Placemark without description: {name}");
        //        }
        //    }

        //    return badPlacemarks;
        //}
    }
}
