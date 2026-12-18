using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("member")]
public class MemberController : ControllerBase
{
    private IMember member;
    public MemberController(IMember member)
    {
        this.member = member;
    }
    [HttpGet("GetAll")]
    public IActionResult GetAll()
    {
        var result = member.GetAllMembers();
        return Ok(result);
    }
    [HttpGet("GetById/{id}")]
    public IActionResult getId(int id)
    {
        var result = member.GetMember(id);
        return Ok(result);
    }
    [HttpPut("Update/{id}")]
    public IActionResult update1(int id, Member members)
    {
        var obj = member.Update(id, members);
        return Ok(obj);
    }
    [HttpDelete("Delete/{id}")]
    public IActionResult delete(int id)
    {
        var obj = member.Delete(id);
        return Ok(obj);
        
    }
    [HttpPost("Add")]
    public IActionResult post(Member members)
    {
        var obj = member.Add(members);
        return Ok(obj);
    }
    [HttpGet("GetByName/{name}")]
    public IActionResult getname(String? name)
    {
        var obj = member.GetByName(name);
        return Ok(obj);
    }
    [HttpGet("GetbyAddress/{add}")]
    public IActionResult getByAddress(String? add)
    {
        var obj = member.GetByAddress(add);
        return Ok(obj);
    }
}