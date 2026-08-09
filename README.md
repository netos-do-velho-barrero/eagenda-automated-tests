# 📅 e-Agenda | Suíte de Testes Automatizados 🚀

> **Gerenciamento completo de contatos, compromissos, despesas e tarefas com cobertura automatizada de testes, desenvolvido na Academia do Programador.**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET_10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![xUnit](https://img.shields.io/badge/Tests-xUnit-blue?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Conclu%C3%ADdo-brightgreen?style=for-the-badge)

---

## 📋 Sobre o Projeto

O **e-Agenda** é uma aplicação web desenvolvida no curso da Academia do Programador [[4](https://www.academiadoprogramador.net/)]. O objetivo do sistema é organizar a rotina diária através dos módulos de Contatos, Compromissos, Categorias, Despesas e Tarefas. Esta versão possui foco em qualidade de software garantida por testes automatizados.

<br>



## 🧪 Estrutura e Explication dos Testes Automatizados

A suíte de testes do projeto está dividida em três projetos principais localizados na pasta `tests/`:

### 1. 🔬 `eAgenda.Testes.Unidade` (Testes de Unidade)
- **O que faz:** Testa isoladamente a lógica das classes de domínio e regras de negócio, sem acessar banco de dados ou serviços externos.
- **Lógica testada em cada módulo:**
  - **Contatos:** Validação de formato de e-mail e telefone; impedimento de duplicidade.
  - **Compromissos:** Verificação e bloqueio de conflitos de horário entre compromissos.
  - **Categorias e Despesas:** Garantia do vínculo obrigatório e cálculos de valores.
  - **Tarefas e Itens:** Atualização automática do percentual de conclusão (%) ao marcar itens.

### 2. 🔗 `eAgenda.Testes.Integracao` (Testes de Integração)
- **O que faz:** Valida a comunicação entre as camadas da aplicação, os repositórios e o banco de dados.
- **Lógica testada:**
  - Persistência e leitura correta de dados no banco.
  - Integridade referencial (ex: bloqueio da exclusão de contatos com compromissos vinculados).

### 3. 🌐 `eAgenda.Testes.E2E` (Testes End-to-End)
- **O que faz:** Simula a navegação e ações reais do usuário final na interface web (browser).
- **Lógica testada:**
  - Preenchimento e envio de formulários nas telas.
  - Fluxo completo de cadastro, edição e exclusão visual dos registros.

<br>

## ✨ Funcionalidades

### 🎴 Módulo de Contatos
- Cadastrar, editar, visualizar e excluir contatos
- Campos obrigatórios: Nome (2–100 caracteres), E-mail (formato válido) e Telefone `(XX) XXXX-XXXX` ou `(XX) XXXXX-XXXX`
- Campos opcionais: Cargo e Empresa
- Controle de unicidade: não é permitido cadastrar contatos com mesmo e-mail e/ou telefone
- Validação de integridade: bloqueio de exclusão caso haja compromissos vinculados ao contato

### 📅 Módulo de Compromissos
- Cadastrar, editar, visualizar e excluir compromissos
- Campos obrigatórios: Assunto (2–100 caracteres), Data de Ocorrência, Hora de Início, Hora de Término e Tipo (Remoto ou Presencial)
- Regra de preenchimento condicional: exige **Local** (se presencial) ou **Link** (se remoto)
- Campo opcional: Vinculação com Contato
- Validação de horário: bloqueio automático em caso de conflito de horários entre compromissos

### 🏷️ Módulo de Categorias
- Cadastrar, editar, visualizar e excluir categorias
- Visualizar todas as despesas associadas a uma determinada categoria
- Campos obrigatórios: Título (2–100 caracteres)
- Controle de unicidade: não permite categorias com o mesmo título
- Validação de integridade: impede a exclusão de categorias que possuem despesas vinculadas

### 💰 Módulo de Despesas
- Cadastrar, editar, visualizar e excluir despesas
- Campos obrigatórios: Descrição (2–100 caracteres), Valor (R$), Forma de Pagamento (À Vista, Crédito ou Débito) e vínculo com 1 ou mais Categorias
- Campo opcional: Data de Ocorrência (preenchida automaticamente com a data de cadastro, caso não informada)

### 📋 Módulo de Tarefas
- Cadastrar, editar, visualizar e excluir tarefas
- Visualização filtrada: todas as tarefas, tarefas pendentes e tarefas concluídas
- Agrupamento automático por Prioridade (Baixa, Normal, Alta)
- Campos obrigatórios: Título (2–100 caracteres), Prioridade, Data de Criação, Data de Conclusão, Status e Percentual Concluído
- Suporte a subitens de checklist vinculados à tarefa

### 🔹 Itens de Tarefas
- Adicionar ou remover itens de uma tarefa específica
- Marcar itens como concluídos, recalculando automaticamente o percentual (%) de conclusão da tarefa pai
- Campos obrigatórios: Título (2–100 caracteres), Status de Conclusão e Tarefa vinculada

<br>
## 🚀 Como Executar os Testes

```bash
# Executar todos os testes da solução
dotnet test

# Executar apenas os Testes de Unidade
dotnet test tests/eAgenda.Testes.Unidade

# Executar apenas os Testes de Integração
dotnet test tests/eAgenda.Testes.Integracao

# Executar apenas os Testes E2E
dotnet test tests/eAgenda.Testes.E2E
