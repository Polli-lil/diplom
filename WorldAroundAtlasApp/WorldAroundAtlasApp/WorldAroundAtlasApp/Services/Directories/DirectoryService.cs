using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using WorldAroundAtlasApp.Models;
using WorldAroundAtlasApp.Services.HttpHelpers;

namespace WorldAroundAtlasApp.Services.Directories
{
    public class DirectoryService
    {
        private const string Url = "https://xn----7sbfkf5bif1g.com";

        public DirectoryService()
        {

        }

        public async Task<List<CreatureDirectory>> GetItemsAsync()
        {
            try
            {
                return await HttpHelper.GetAsync<List<CreatureDirectory>>(Url);
            }
            catch (Exception ex)
            {
                return new List<CreatureDirectory>();
            }
        }
    }
}
