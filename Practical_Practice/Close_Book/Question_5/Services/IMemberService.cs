public interface IMemberService
{
    List<Member>GetAllMembers();
    Member Create(Member member);
    Member Update(int id,Member member);
    Member Delete(int id);
    Member GetById(int id);
}