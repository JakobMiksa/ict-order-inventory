using ICT.DataAccess;
using ICT.Model;

namespace ICT.BusinessLogic;

public class MemberLogic
{
    private readonly MemberAccess _memberAccess;

    public MemberLogic(string connectionString)
    {
        _memberAccess = new MemberAccess(connectionString);
    }

    public Member? Login(string email, string password)
    {
        Member? member = _memberAccess.GetByEmail(email.Trim());
        if (member == null)
        {
            return null;
        }

        if (!PasswordHasher.IsCorrect(password, member.PasswordSalt, member.PasswordHash))
        {
            return null;
        }

        return member;
    }
}
