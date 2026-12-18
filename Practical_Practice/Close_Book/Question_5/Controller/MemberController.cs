using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
[ApiController]
[Route("Member")]
public class MemberController : ControllerBase
{
    private IMemberService memberService;
    public MemberController(IMemberService memberService)
    {
        this.memberService=memberService;
    }
    [HttpGet("getall")]
    public IActionResult getallmembers()
    {
        var obj = memberService.GetAllMembers();
        if(obj != null)
        {
            return Ok(obj);
        }
        return NotFound("Members not found");
    }
    [HttpGet("getbyid/{id}")]
    public IActionResult getbyid(int id)
    {
        var obj = memberService.GetById(id);
        if (obj != null)
        {
            return Ok(obj);
        }
        return NotFound("Member not found");
    }
    [HttpDelete("delete")]
    public IActionResult delete(int id)
    {
        var obj = memberService.Delete(id);
        if (obj != null)
        {
            return Ok(obj);
        }
        return BadRequest("Member is not there");
    }
    [HttpPut("update/{id}")]
    public IActionResult update(int id, Member updatemember)
    {
        var obj = memberService.Update(id, updatemember);
        if (obj != null)
        {
            return Ok(obj);
        }
        return BadRequest("Member not updated");
    }
    [HttpPost("create")]
    public IActionResult create(Member member)
    {
        var obj = memberService.Create(member);
        if(obj != null)
        {
            return CreatedAtAction(
                nameof(getbyid),
                new{id = obj.Id},
                obj
            );
        }
        return BadRequest("Unable to create Member");
    }
}