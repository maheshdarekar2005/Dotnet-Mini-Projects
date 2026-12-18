public interface IMember
{
    List<Member>GetAllMembers();
    Member GetMember(int id);
    Member Add(Member employee);
    Member Update(int id,Member memberChanges);
    Member Delete(int id);
    List<Member> GetByName(String? Name);
    List<Member>GetByAddress(String? Address);
}