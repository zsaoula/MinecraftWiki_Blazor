using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using SaveYourServer.Models;
using SaveYourServer.Services;

namespace SaveYourServer.Pages
{
    public partial class Add
    {
        [Inject]
        public NavigationManager NavigationManager { get; set; }

        //[Inject]
        //public ILocalStorageService LocalStorage { get; set; }

        [Inject]
        public IDataService DataService { get; set; }

        //[Inject]
        //public IWebHostEnvironment WebHostEnvironment { get; set; }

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
            await DataService.Add(serverModel);

            NavigationManager.NavigateTo("list");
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

