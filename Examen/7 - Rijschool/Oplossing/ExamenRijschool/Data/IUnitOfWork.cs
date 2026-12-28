using ExamenRijschool.Repositories;

namespace ExamenRijschool.Data;

public interface IUnitOfWork
{
    IInstructeurRepository InstructeurRepository { get; }
    ILeerlingRepository LeerlingRepository { get; }
    IVoertuigRepository VoertuigRepository { get; }

    Task<int> SaveChangesAsync();
}
