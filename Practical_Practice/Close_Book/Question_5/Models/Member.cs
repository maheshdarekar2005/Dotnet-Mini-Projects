public class Member
{
    public int Id{get;set;}
    static int getId;
    public String? Name{get;set;}
    public String? Email{get;set;}
    public Member()
    {
        Id = ++getId;
    }
}