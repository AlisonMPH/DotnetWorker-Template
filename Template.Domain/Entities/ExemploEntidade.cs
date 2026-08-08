namespace Template.Domain.Entities;

public class ExemploEntidade
{
	public long Id { get; set; }
	public string? Nome { get; set; }
	public string Situacao { get; set; } = "P";
	public DateTime DataSolicitacao { get; set; }
	public DateTime? DataProcessamento { get; set; }
	public int Tentativas { get; set; }
	public string? MensagemErro { get; set; }
}
