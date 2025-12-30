using MagneticFieldSaaS.Models;
using MagneticFieldSaaS.Services;
using Microsoft.AspNetCore.Mvc;

namespace MagneticFieldSaaS.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FieldController : ControllerBase
    {
        private readonly IFieldCalculator _calculator;

        public FieldController(IFieldCalculator calculator)
        {
            _calculator = calculator;
        }


        [HttpPost("helix")]
        public ActionResult<FieldResponse> ComputeHelixField([FromBody] HelixFieldRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _calculator.ComputeHelixField(request);
            return Ok(result);
        }

        [HttpPost("rectangular-frame")]
        public ActionResult<FieldResponse> ComputeRectangularFrameField(
            [FromBody] RectangularFrameRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _calculator.ComputeRectangularFrameField(request);
            return Ok(result);
        }

        [HttpPost("rectangular-frame-ribbon")]
        public ActionResult<FieldResponse> ComputeRectangularFrameRibbon(
            [FromBody] RectangularFrameRibbonRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _calculator.ComputeRectangularFrameRibbonField(request);
            return Ok(result);
        }

        [HttpPost("double-cylinder")]
        public ActionResult<FieldResponse> ComputeDoubleCylinder(
            [FromBody] DoubleCylinderRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _calculator.ComputeDoubleCylinderField(request);
            return Ok(result);
        }
        [HttpPost("archimedes-spiral")]
        public ActionResult<FieldResponse> ComputeArchimedesSpiralField(
            [FromBody] ArchimedesSpiralFieldRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _calculator.ComputeArchimedesSpiralField(request);
            return Ok(result);
        }

        [HttpPost("helmholtz-rings")]
        public ActionResult<FieldResponse> ComputeHelmholtzRingsField(
            [FromBody] HelmholtzRingsFieldRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _calculator.ComputeHelmholtzRingsField(request);
            return Ok(result);
        }
    }
}
