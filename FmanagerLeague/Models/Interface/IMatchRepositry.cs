namespace FmanagerLeague.Models.Interface
{
    public interface IMatchRepositry
    {
        public Match Add(Match match,Team team);
        public List<Match> GetAll();
        public Match Get(int id,int Id2);
    }
}
