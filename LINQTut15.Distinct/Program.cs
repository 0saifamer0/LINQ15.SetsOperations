using LINQTut15.Shared;

namespace LINQTut15.Distinct
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var participantsM1M2 = Repository.Meeting1.Participants.Concat(Repository.Meeting2.Participants);
            participantsM1M2.Print("Meeting 1 and Meeting 2 Participants");

            var distinctParticipantsM1M2UsingDistinct = participantsM1M2.Distinct();
            distinctParticipantsM1M2UsingDistinct.Print("Meeting 1 and Meeting 2 Distinct Participants");

            var distinctParticipantsM1M2UsingDistinctBy = participantsM1M2.DistinctBy(e => e.EmployeeNo);
            distinctParticipantsM1M2UsingDistinctBy.Print("Meeting 1 and Meeting 2 DistinctBy Participants");

            Console.ReadKey();
        }
    }
}
