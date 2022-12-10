using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SaveYourServer.Models;

namespace SaveYourServer.Pages
{
    public partial class Add
    {
        [Inject]
        public ILocalStorageService LocalStorage { get; set; }

        [Inject]
        public IWebHostEnvironment WebHostEnvironment { get; set; }

        /// <summary>
        /// The default enchant categories.
        /// </summary>
        private List<string> typeCategories = new List<string>() { "survie", "uhc", "pvp faction", "practice", "build", "créatif", "public" };

        /// <summary>
        /// The default repair with.
        /// </summary>
        private List<string> versionCategories = new List<string>() { "1.7", "1.8", "1.9", "1.10", "1.11", "1.12", "1.13", "1.14", "1.15", "1.16","1.17","1.18","1.19" };

        /// <summary>
        /// The current item model
        /// </summary>
        private ServerModel serverModel = new()
        {
            Type = new List<string>(),
            Version = new List<string>()
        };

        private async void HandleValidSubmit()
        {
            // Get the current data
            var currentData = await LocalStorage.GetItemAsync<List<Server>>("data");

            // Simulate the Id
            serverModel.Id = currentData.Max(s => s.Id) + 1;

            // Add the item to the current data
            currentData.Add(new Server
            {
                Id = serverModel.Id,
                Ip = serverModel.Ip,
                Name = serverModel.Name,
                Type = serverModel.Type,
                Version = serverModel.Version,
                NumberPeopleMax = serverModel.NumberPeopleMax,
                CreatedDate = serverModel.CreatedDate
            });

            // Save the image
            var imagePathInfo = new DirectoryInfo($"{WebHostEnvironment.WebRootPath}/images");

            // Check if the folder "images" exist
            if (!imagePathInfo.Exists)
            {
                imagePathInfo.Create();
            }

            // Determine the image name
            var fileName = new FileInfo($"{imagePathInfo}/{serverModel.Name}.png");

            // Write the file content
            await File.WriteAllBytesAsync(fileName.FullName, serverModel.Image);

            // Save the data
            await LocalStorage.SetItemAsync("data", currentData);
        }

        private async Task LoadImage(InputFileChangeEventArgs e)
        {
            // Set the content of the image to the model
            using (var memoryStream = new MemoryStream())
            {
                await e.File.OpenReadStream().CopyToAsync(memoryStream);
                serverModel.Image = memoryStream.ToArray();
            }
        }

        private void OnVersionChange(string item, object checkedValue)
        {
            if ((bool)checkedValue)
            {
                if (!serverModel.Version.Contains(item))
                {
                    serverModel.Version.Add(item);
                }

                return;
            }

            if (serverModel.Version.Contains(item))
            {
                serverModel.Version.Remove(item);
            }
        }

        private void OnTypeChange(string item, object checkedValue)
        {
            if ((bool)checkedValue)
            {
                if (!serverModel.Type.Contains(item))
                {
                    serverModel.Type.Add(item);
                }

                return;
            }

            if (serverModel.Type.Contains(item))
            {
                serverModel.Type.Remove(item);
            }
        }
    }
}

