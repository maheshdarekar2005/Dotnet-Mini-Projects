public class MemberService : IMember
{
    static List<Member> listMembers = new List<Member>
    {
        new Member{MemberId = 1, FirstName="Mahesh", LastName="Darekar", Address="Ahilyanagar"},
        new Member{MemberId = 2, FirstName="Aarav", LastName="Patil", Address="Pune"},
        new Member{MemberId = 3, FirstName="Sneha", LastName="Kulkarni", Address="Mumbai"},
        new Member{MemberId = 4, FirstName="Rohan", LastName="Deshmukh", Address="Nashik"},
        new Member{MemberId = 5, FirstName="Priya", LastName="Joshi", Address="Nagpur"},
        new Member{MemberId = 6, FirstName="Vikram", LastName="Shinde", Address="Kolhapur"},
        new Member{MemberId = 7, FirstName="Ananya", LastName="Jadhav", Address="Satara"},
        new Member{MemberId = 8, FirstName="Siddharth", LastName="Pawar", Address="Chhatrapati Sambhajinagar"},
        new Member{MemberId = 9, FirstName="Pooja", LastName="Gaikwad", Address="Solapur"},
        new Member{MemberId = 10, FirstName="Aditya", LastName="Chavan", Address="Thane"},
        new Member{MemberId = 11, FirstName="Neha", LastName="Kadam", Address="Sangli"},
        new Member{MemberId = 12, FirstName="Omkar", LastName="More", Address="Ratnagiri"},
        new Member{MemberId = 13, FirstName="Kavita", LastName="Bhosale", Address="Amravati"},
        new Member{MemberId = 14, FirstName="Pranav", LastName="Sawant", Address="Sindhudurg"},
        new Member{MemberId = 15, FirstName="Shruti", LastName="Gokhale", Address="Jalgaon"},
        new Member{MemberId = 16, FirstName="Nikhil", LastName="Salunkhe", Address="Latur"},
        new Member{MemberId = 17, FirstName="Rutuja", LastName="Mane", Address="Beed"},
        new Member{MemberId = 18, FirstName="Saurabh", LastName="Thorat", Address="Baramati"},
        new Member{MemberId = 19, FirstName="Manasi", LastName="Phadke", Address="Alibag"},
        new Member{MemberId = 20, FirstName="Tushar", LastName="Kale", Address="Nanded"},
    };
    public Member Add(Member employee)
    {
        employee.MemberId = listMembers.Max(x=>x.MemberId)+1;
        listMembers.Add(employee);
        return employee;
    }

    public Member Delete(int id)
    {
        Member member = listMembers.SingleOrDefault(x=>x.MemberId==id);
        if(member != null)
        {
            listMembers.Remove(member);
        }
        return member;
    }

    public List<Member> GetAllMembers()
    {
        return listMembers;
    }

    public List<Member> GetByAddress(string? Address)
    {
        return listMembers.FindAll(x=>x.Address==Address);
    }

    public List<Member> GetByName(string? Name)
    {
        return listMembers.FindAll(x=>x.FirstName==Name);
    }

    public Member GetMember(int id)
    {
        return listMembers.SingleOrDefault(x=>x.MemberId==id);
    }

    public Member Update(int id, Member memberChanges)
    {
        var obj = listMembers.SingleOrDefault(x=>x.MemberId==id);
        if (obj != null)
        {
            obj.FirstName=memberChanges.FirstName;
            obj.LastName=memberChanges.LastName;
            obj.Address=memberChanges.Address;
        }
        return obj;
    }
}