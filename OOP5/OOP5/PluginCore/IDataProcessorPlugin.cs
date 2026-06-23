using System.Collections.Generic;
using OOP5;

namespace OOP5.PluginCore
{
    /// <summary>
    /// Interface for data processing plugins.
    /// Allows transformation of shape data before saving and after loading.
    /// </summary>
    public interface IDataProcessorPlugin
    {
        /// <summary>
        /// Gets the name of the processor (e.g., "XML to JSON", "JSON to XML")
        /// </summary>
        string ProcessorName { get; }

        /// <summary>
        /// Gets the description of what this processor does
        /// </summary>
        string Description { get; }

        /// <summary>
        /// Gets the file extension for this format (e.g., ".json", ".xml")
        /// </summary>
        string FileExtension { get; }

        /// <summary>
        /// Processes shapes before saving to file
        /// </summary>
        string ProcessBeforeSave(List<Shape> shapes);

        /// <summary>
        /// Processes data after loading from file
        /// </summary>
        List<Shape> ProcessAfterLoad(string data);

        /// <summary>
        /// Checks if this processor can handle the given file
        /// </summary>
        bool CanProcess(string filePath);
    }
}