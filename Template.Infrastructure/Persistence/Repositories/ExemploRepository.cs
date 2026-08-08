using Dapper;
using System.Diagnostics.CodeAnalysis;
using Template.Domain.Entities;
using Template.Domain.Interfaces.Persistence.Repositories;
using Template.Domain.Interfaces.Persistence.UnitsOfWork;

namespace Template.Infrastructure.Persistence.Repositories;

[ExcludeFromCodeCoverage]
public class ExemploRepository(IUnitOfWork unitOfWork) : IExemploRepository
{
	private readonly IUnitOfWork _unitOfWork = unitOfWork;

	public async Task<IEnumerable<ExemploEntidade>> ObterPendentesAsync()
	{
		const string sql = @"
            SELECT
                ID,
                NOME,
                SITUACAO,
                DATA_SOLICITACAO,
                DATA_PROCESSAMENTO,
                TENTATIVAS,
                MENSAGEM_ERRO
            FROM EXEMPLO_TABELA
            WHERE SITUACAO = 'P'
            ORDER BY DATA_SOLICITACAO";

		return await _unitOfWork.Connection.QueryAsync<ExemploEntidade>(sql);
	}

	public async Task AtualizarProcessadoAsync(long id)
	{
		const string sql = @"
            UPDATE EXEMPLO_TABELA
            SET SITUACAO = 'T',
                DATA_PROCESSAMENTO = GETDATE()
            WHERE ID = @Id";

		await _unitOfWork.Connection.ExecuteAsync(sql, new { Id = id });
	}
}
