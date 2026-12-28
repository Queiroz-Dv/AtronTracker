using Application.DTO;
using Application.Resources;
using Domain.Enums;
using Shared.Application.Resources;
using Shared.Application.Services;
using Shared.Extensions;
using Shared.Extensions.RegraExtensions;

namespace Application.Validacoes
{
    /// <summary>
    /// Validador para TarefaDTO seguindo o padrão IValidador
    /// </summary>
    public class TarefaValidador : Validador<TarefaDTO>
    {
        public TarefaValidador()
        {
            RegrasParaDestinoInicial();
            RegrasParaUsuario();
            RegrasParaDepartamento();
            RegrasParaCargo();
            RegrasParaTitulo();
            RegrasParaConteudo();
            RegrasParaPeriodo();
            RegrasParaEstadoDaTarefa();
        }

        private void RegrasParaDestinoInicial()
        {
            RegraPara(x => x.DestinoInicial)
                 .DeveSer(d => d.IsNotNullOrEmpty() &&
                      Enum.GetValues<DestinoInicialTarefa>()
                          .Any(e => e.GetDescription() == d.Trim()))
                .ComMensagem(string.Format(NotificacoesPadronizadas.ErroCampoObrigatorio, TarefaResource.Campo_DestinoInicial));
        }

        private void RegrasParaUsuario()
        {
            RegraPara(x => x.UsuarioCodigo)
                .Quando(x => x.DestinoInicial == DestinoInicialTarefa.Usuario.GetDescription())
                .NaoVazio()
                .ComMensagem(string.Format(NotificacoesPadronizadas.ErroCampoObrigatorio, TarefaResource.Campo_Usuario));

            RegrasParaTamanhoCodigo(x => x.UsuarioCodigo, TarefaResource.Campo_Usuario);
        }

        private void RegrasParaDepartamento()
        {
            RegraPara(x => x.DepartamentoCodigo)
                .Quando(x => x.DestinoInicial == DestinoInicialTarefa.DepartamentoCargo.GetDescription())
                .NaoVazio()
                .ComMensagem(string.Format(NotificacoesPadronizadas.ErroCampoObrigatorio, TarefaResource.Campo_Departamento));

            RegrasParaTamanhoCodigo(x => x.DepartamentoCodigo, TarefaResource.Campo_Departamento);
        }

        private void RegrasParaCargo()
        {
            RegrasParaTamanhoCodigo(x => x.CargoCodigo, TarefaResource.Campo_Cargo);
        }

        private void RegrasParaTitulo()
        {
            RegraPara(x => x.Titulo)
                .NaoVazio()
                .ComMensagem(string.Format(NotificacoesPadronizadas.ErroCampoObrigatorio, TarefaResource.Campo_Titulo));

            RegraPara(x => x.Titulo)
                .TamanhoMenorOuIgualA(50)
                .ComMensagem(TarefaResource.Erro_TituloTamanhoMaximo);
        }

        private void RegrasParaConteudo()
        {
            RegraPara(x => x.Conteudo)
                .Quando(x => !string.IsNullOrEmpty(x.Conteudo))
                .TamanhoMenorOuIgualA(2500)
                .ComMensagem(TarefaResource.Erro_ConteudoTamanhoMaximo);
        }

        private void RegrasParaPeriodo()
        {
            RegraPara(x => x)
                .DeveSer(t => t.DataInicial <= t.DataFinal)
                .ComMensagem(TarefaResource.Erro_PeriodoInvalido);
        }

        private void RegrasParaEstadoDaTarefa()
        {
            RegraPara(x => x.EstadoDaTarefa)
                .DeveSer(e => e != null && e.Id > 0)
                .ComMensagem(string.Format(NotificacoesPadronizadas.ErroCampoObrigatorio, TarefaResource.Campo_EstadoDaTarefa));
        }

        private void RegrasParaTamanhoCodigo(Func<TarefaDTO, string> codigo, string campo)
        {
            RegraPara(codigo)
                .Quando(x => !string.IsNullOrEmpty(codigo(x)))
                .TamanhoMaiorOuIgualA(3)
                .ComMensagem(string.Format(TarefaResource.Erro_CodigoTamanhoMinimo, campo.ToLower()));

            RegraPara(codigo)
                .Quando(x => !string.IsNullOrEmpty(codigo(x)))
                .TamanhoMenorOuIgualA(10)
                .ComMensagem(string.Format(TarefaResource.Erro_CodigoTamanhoMaximo, campo.ToLower()));
        }
    }
}