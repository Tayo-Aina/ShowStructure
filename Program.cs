using System;
using System.IO;
using System.Windows.Forms;

namespace ShowFolderCreator
{
    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Console.WriteLine("Please select the location where you want to create the show folder...");
            
            string currentDirectory = string.Empty;
            using (var folderBrowser = new FolderBrowserDialog())
            {
                folderBrowser.Description = "Select the folder where you want to create the show";
                folderBrowser.UseDescriptionForTitle = true;

                if (folderBrowser.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(folderBrowser.SelectedPath))
                {
                    currentDirectory = folderBrowser.SelectedPath;
                    Console.WriteLine($"Selected location: {currentDirectory}\n");
                }
                else
                {
                    Console.WriteLine("No folder selected. Exiting...");
                    return;
                }
            }

            Console.Write("Enter the name of the show: ");
            string showName = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(showName))
            {
                Console.WriteLine("Show name cannot be empty. Exiting...");
                return;
            }

            string showFolderPath = Path.Combine(currentDirectory, showName);

            try
            {
                // Create the main folder for the show
                if (!Directory.Exists(showFolderPath))
                {
                    Directory.CreateDirectory(showFolderPath);
                    Console.WriteLine($"Created main folder: {showFolderPath}");
                }
                else
                {
                    Console.WriteLine($"Main folder already exists: {showFolderPath}");
                }

                Console.WriteLine($"Enter the total number of seasons for '{showName}' (e.g., '5' for seasons 1-5),");
                Console.WriteLine("specify exact seasons separated by commas (e.g., '3,6,9'),");
                Console.Write("or type 'only' after a number for just one season (e.g., '5 only'): ");
                string seasonsInput = Console.ReadLine();

                var seasonsToCreate = new System.Collections.Generic.List<int>();

                if (!string.IsNullOrWhiteSpace(seasonsInput))
                {
                    seasonsInput = seasonsInput.Trim();
                    if (seasonsInput.Contains(","))
                    {
                        string[] parts = seasonsInput.Split(',', StringSplitOptions.RemoveEmptyEntries);
                        foreach (var part in parts)
                        {
                            if (int.TryParse(part.Trim(), out int seasonNum) && seasonNum > 0)
                            {
                                seasonsToCreate.Add(seasonNum);
                            }
                        }
                    }
                    else if (seasonsInput.EndsWith("only", StringComparison.OrdinalIgnoreCase))
                    {
                        string numPart = seasonsInput.Substring(0, seasonsInput.Length - 4).Trim();
                        if (int.TryParse(numPart, out int seasonNum) && seasonNum > 0)
                        {
                            seasonsToCreate.Add(seasonNum);
                        }
                    }
                    else if (int.TryParse(seasonsInput, out int totalSeasons) && totalSeasons > 0)
                    {
                        for (int i = 1; i <= totalSeasons; i++)
                        {
                            seasonsToCreate.Add(i);
                        }
                    }
                }

                if (seasonsToCreate.Count > 0)
                {
                    foreach (int i in seasonsToCreate)
                    {
                        // Format the season folder name (e.g., "Season 01", "Season 02")
                        string seasonFolderName = $"Season {i:D2}";
                        string seasonFolderPath = Path.Combine(showFolderPath, seasonFolderName);

                        // Create the season folder
                        if (!Directory.Exists(seasonFolderPath))
                        {
                            Directory.CreateDirectory(seasonFolderPath);
                            Console.WriteLine($"  Created folder: {seasonFolderPath}");
                        }
                        else
                        {
                            Console.WriteLine($"  Folder already exists: {seasonFolderPath}");
                        }
                    }
                    Console.WriteLine("\nAll season folders created successfully!");
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a positive integer or comma-separated numbers.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
