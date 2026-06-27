
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AssetService.Models;
using AssetService.Services;
using AssetService.DTOs;


namespace AssetService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize]
    public class AssetsController : ControllerBase
    {
        private readonly IAssetService _assetService;
       

        public AssetsController(IAssetService assetService)
        {
            _assetService = assetService;
            
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AssetDto>>> GetAssets()
        {
            var assets = await _assetService.GetAssetsAsync();
            return Ok(assets);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AssetDto>> GetAsset(int id)
        {
            var asset = await _assetService.GetAssetByIdAsync(id);
            if (asset == null) return NotFound();
            return Ok(asset);
        }

        //[Authorize(Roles = "Admin,Supervisor")]
        [HttpPost]
        public async Task<ActionResult<AssetDto>> AddAsset([FromBody] Asset asset)
        {
            var created = await _assetService.AddAssetAsync(asset);

            

            return CreatedAtAction(nameof(GetAsset), new { id = created.AssetID }, created);
        }

        [Authorize(Roles = "Admin,Supervisor")]
        [HttpPut("{id}")]
        public async Task<ActionResult<AssetDto>> UpdateAsset(int id, [FromBody] Asset asset)
        {
            var updated = await _assetService.UpdateAssetAsync(id, asset);
            if (updated == null) return NotFound();
            return Ok(updated);
        }
    }
}
