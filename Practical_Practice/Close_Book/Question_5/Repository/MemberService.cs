public class MemberService : IMemberService
{
    private static List<Member> memberList;
    public MemberService()
    {
        memberList = new List<Member>()
        {
            new Member{Name="Mahesh",Email="maheshdarekar2005@gmail.com"},
            new Member{Name="Shreyas",Email="shreyas@gmail.com"},
            new Member{Name="Tejas",Email="tejas@gmail.com"},
            new Member{Name="Ritesh",Email="ritesh@gmail.com"}
        };
    }

    public Member Create(Member member)
    {
        if (member != null)
        {
            member.Id=memberList.Max(x=>x.Id)+1;
            memberList.Add(member);
            return member;
        }
        return null;
    }

    public Member Delete(int id)
    {
        var obj = memberList.SingleOrDefault(x => x.Id == id);
        if (obj != null)
        {
            memberList.Remove(obj);
            return obj;
        }
        return null;
    }

    public List<Member> GetAllMembers()
    {
        return memberList;
    }

    public Member GetById(int id)
    {
        var obj = memberList.SingleOrDefault(x => x.Id == id);
        if (obj != null)
        {
            return obj;
        }
        return null;
    }

    public Member Update(int id, Member member)
    {
        var obj = memberList.SingleOrDefault(x=>x.Id==id);
        if(obj != null)
        {
            obj.Name=member.Name;
            obj.Email=member.Email;
            return obj;
        }
        return null;
    }
}