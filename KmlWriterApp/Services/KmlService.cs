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

            await CreateKmlFileAsync(filtered, startDate, endDate);
        }

        public static async Task<string> CreateKmlFileAsync(IEnumerable<Location> locations, DateTime startDate, DateTime endDate)
        {
            // Create KML document from scratch
            XDocument kmlDocument = new XDocument(
                new XDeclaration("1.0", "utf-8", null),
                new XElement("kml",
                    new XAttribute(XNamespace.Xmlns + "kml", "http://www.opengis.net/kml/2.2"),
                    new XAttribute(XNamespace.Xmlns + "mwm", "https://omaps.app"),
                    new XElement("Document",
                        new XElement("name", $"Locations from {startDate:yyyy-MM-dd} to {endDate:yyyy-MM-dd}"),
                        new XElement("description", $"Generated location data for {locations.Count()} points"),
                         new XElement("Style",
                        new XAttribute("id", "placemark-yellow"),
                        new XElement("IconStyle",
                        new XElement("Icon",
                            new XElement("href", "https://maps.gstatic.com/mapfiles/ridefinder-images/mm_20_yellow.png")
                            )
                        )
                    ),
                        // Add each location as a Placemark
                        locations.Select(location => CreatePlacemarkElement(location))
                    )
                )
            );

            // Filter locations by date if needed
            var filteredLocations = locations.Where(l => l.RealTime >= startDate && l.RealTime <= endDate);

            // Generate filename with date range
            string fileName = $"Locations_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.kml";
            string newKmlFilePath = Path.Combine(Environment.CurrentDirectory, fileName);

            kmlDocument.Save(newKmlFilePath);

            return $"KML file has been created successfully at: {newKmlFilePath} with {filteredLocations.Count()} locations!";
        }

        private static XElement CreatePlacemarkElement(Location location)
        {
            XNamespace kmlNamespace = "http://www.opengis.net/kml/2.2";
            XNamespace mwmNamespace = "https://omaps.app";

            return new XElement("Placemark",
                // Basic KML elements
                new XElement("name", !string.IsNullOrEmpty(location.Name) ? location.Name : $"Id: {location.LocationId} - {location.RealTime:yyyy-MM-ddTHH:mm:ssZ}"),
                new XElement("description", $"Country: {location.Country}"),
                new XElement("styleUrl", "#placemark-yellow"),

                // Time stamp if available
                location.RealTime != DateTime.MinValue ?
                    new XElement("TimeStamp",
                        new XElement("when", location.RealTime.ToString("yyyy-MM-ddTHH:mm:ssZ"))
                    ) : null,

                // Point geometry
                new XElement("Point",
                    new XElement("altitudeMode", "absolute"),
                    new XElement("coordinates",
                        $"{location.Longitude},{location.Latitude},{location.Altitude}")
                ),

                // Extended data for additional location properties
                new XElement("ExtendedData",
                    new XElement(mwmNamespace + "name",
                        new XElement(mwmNamespace + "lang",
                            new XAttribute("lang", "en"),
                            location.Name ?? $"Location {location.LocationId}"
                        )
                    ),
                    new XElement(mwmNamespace + "description",
                        new XElement(mwmNamespace + "lang",
                            new XAttribute("lang", "en"),
                            location.Description ?? location.Country ?? ""
                        )
                    ),
                    new XElement(mwmNamespace + "customName",
                        new XElement(mwmNamespace + "lang",
                            new XAttribute("lang", "en"),
                            location.Name ?? location.Country ?? ""
                        )
                    ),
                    new XElement(mwmNamespace + "locationId",
                        location.LocationId.ToString()
                    ),
                    new XElement(mwmNamespace + "country",
                        location.Country ?? "Unknown"
                    ),
                    new XElement(mwmNamespace + "pDate",
                        location.PDate ?? ""
                    ),
                    new XElement(mwmNamespace + "coord",
                        location.Coord ?? $"{location.Latitude},{location.Longitude}"
                    )
                )
            );
        }

        //public async Task GenerateKmlFileAsync(IEnumerable<Location> locations, DateTime startDate, DateTime endDate)
        //{
        //    // Testing only
        //    foreach (var location in locations)
        //    {
        //        var country = location.Country ?? "Unknown";
        //        await _output.WriteLineAsync($"Id: {location.LocationId}, Date: {location.RealTime} Country: {country} -- {location.Latitude} - {location.Longitude}");
        //    }
        //}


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
