using System.Collections.Concurrent;
using System.Text;
using Newtonsoft.Json;

namespace DiscountCodeServer.Services;

/// <summary>
/// Core service for generating and managing discount codes.
/// Author: Carl Nathan Mier (carlnathanmier@gmail.com)
/// Date: August 25, 2025
/// </summary>

public class DiscountCodeService
{
    private readonly ConcurrentDictionary<string, bool> _usedCodes = new();
    private readonly ConcurrentDictionary<string, bool> _generatedCodes = new();
    private readonly string _dataFilePath = "discount_codes.json";
    private readonly object _lockObject = new();
    private readonly Random _random = new();

    public DiscountCodeService()
    {
        LoadCodesFromFile();
    }

    /// <summary>
    /// Generates the specified number of unique discount codes
    /// </summary>
    /// <param name="count">Number of codes to generate (max 2000)</param>
    /// <param name="length">Length of each code (7-8 characters)</param>
    /// <returns>List of generated codes</returns>
    public List<string> GenerateCodes(ushort count, byte length)
    {
        if (count > 2000)
        {
            throw new ArgumentException("Maximum 2000 codes can be generated in a single request");
        }

        if (length < 7 || length > 8)
        {
            throw new ArgumentException("Code length must be between 7 and 8 characters");
        }

        var codes = new List<string>();
        var attempts = 0;
        const int maxAttempts = 10000; // Prevent infinite loops

        while (codes.Count < count && attempts < maxAttempts)
        {
            var code = GenerateRandomCode(length);
            
            if (_generatedCodes.TryAdd(code, true))
            {
                codes.Add(code);
            }
            
            attempts++;
        }

        if (codes.Count > 0)
        {
            SaveCodesToFile();
        }

        return codes;
    }

    /// <summary>
    /// Attempts to use a discount code
    /// </summary>
    /// <param name="code">The code to use</param>
    /// <returns>Result code: 0 = Success, 1 = Code not found, 2 = Code already used</returns>
    public byte UseCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return 1; // Code not found
        }

        // Check if code exists in generated codes
        if (!_generatedCodes.ContainsKey(code))
        {
            return 1; // Code not found
        }

        // Check if code has already been used
        if (_usedCodes.ContainsKey(code))
        {
            return 2; // Code already used
        }

        // Mark code as used
        if (_usedCodes.TryAdd(code, true))
        {
            SaveCodesToFile();
            return 0; // Success
        }

        return 2; // Code already used (race condition)
    }

    /// <summary>
    /// Generates a random alphanumeric code of specified length
    /// </summary>
    private string GenerateRandomCode(byte length)
    {
        const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
        var stringBuilder = new StringBuilder(length);

        for (int i = 0; i < length; i++)
        {
            stringBuilder.Append(chars[_random.Next(chars.Length)]);
        }

        return stringBuilder.ToString();
    }

    /// <summary>
    /// Saves generated and used codes to file for persistence
    /// </summary>
    private void SaveCodesToFile()
    {
        lock (_lockObject)
        {
            try
            {
                var data = new
                {
                    GeneratedCodes = _generatedCodes.Keys.ToList(),
                    UsedCodes = _usedCodes.Keys.ToList()
                };

                var json = JsonConvert.SerializeObject(data, Formatting.Indented);
                File.WriteAllText(_dataFilePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving codes to file: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Loads generated and used codes from file
    /// </summary>
    private void LoadCodesFromFile()
    {
        lock (_lockObject)
        {
            try
            {
                if (!File.Exists(_dataFilePath))
                {
                    return;
                }

                var json = File.ReadAllText(_dataFilePath);
                var data = JsonConvert.DeserializeObject<dynamic>(json);

                if (data?.GeneratedCodes != null)
                {
                    foreach (string code in data.GeneratedCodes)
                    {
                        _generatedCodes.TryAdd(code, true);
                    }
                }

                if (data?.UsedCodes != null)
                {
                    foreach (string code in data.UsedCodes)
                    {
                        _usedCodes.TryAdd(code, true);
                    }
                }

                Console.WriteLine($"Loaded {_generatedCodes.Count} generated codes and {_usedCodes.Count} used codes from file");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading codes from file: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Gets statistics about the discount codes
    /// </summary>
    public (int Generated, int Used) GetStatistics()
    {
        return (_generatedCodes.Count, _usedCodes.Count);
    }
}

