using System.Data;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Data.SqlClient;

namespace Template.Infrastructure.Persistence.Connections;

/// <summary>
/// Conexão com o banco de dados. Implementa IDbConnection delegando para o
/// provedor concreto (aqui, SQL Server). Para trocar de provedor, substitua
/// o campo interno (ex.: OracleConnection, NpgsqlConnection, MySqlConnection).
/// </summary>
[ExcludeFromCodeCoverage]
public class TemplateDatabaseConnection(string connectionString)
	: IDbConnection
{
	private readonly SqlConnection _connection = new(connectionString);

	[AllowNull]
	public string ConnectionString
	{
		get => _connection.ConnectionString;
		set => _connection.ConnectionString = value;
	}

	public int ConnectionTimeout => _connection.ConnectionTimeout;

	public string Database => _connection.Database;

	public ConnectionState State => _connection.State;

	public IDbTransaction BeginTransaction() => _connection.BeginTransaction();

	public IDbTransaction BeginTransaction(IsolationLevel il) => _connection.BeginTransaction(il);

	public void ChangeDatabase(string databaseName) => _connection.ChangeDatabase(databaseName);

	public void Close() => _connection.Close();

	public IDbCommand CreateCommand() => _connection.CreateCommand();

	public void Open() => _connection.Open();

	public void Dispose() => _connection.Dispose();
}
