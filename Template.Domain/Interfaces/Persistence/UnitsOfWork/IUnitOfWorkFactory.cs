namespace Template.Domain.Interfaces.Persistence.UnitsOfWork;

public interface IUnitOfWorkFactory
{
	IUnitOfWork Create(string connectionString);
}
