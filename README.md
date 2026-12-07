# ⚽ Álbum da Copa do Mundo 2026 — Gerenciador de Figurinhas

Aplicativo mobile multiplataforma desenvolvido em **C# com .NET MAUI** para o gerenciamento completo da coleção e lista de desejos de figurinhas do Álbum da Copa do Mundo de 2026, utilizando persistência local com **SQLite** e organização em **arquitetura MVC**.

---

## 📱 Telas e Funcionalidades

### 1. Menu Principal
- Identidade visual temática da Copa do Mundo de 2026.
- Navegação rápida para as telas de **Cadastro** e **Lista de Figurinhas**.
- Rodapé informativo exibindo a versão do sistema (`v1.0.0`).

### 2. Cadastro de Figurinhas
- Formulário completo com upload/seleção de imagem da figurinha.
- Campos obrigatórios: **Foto**, **Nome do Jogador**, **Seleção**, **Tipo** (Comum ou Especial) e status inicial (**Obtido** / **Desejado**).
- Validação de preenchimento que impede o salvamento de registros incompletos e exibe feedback visual de sucesso ou erro ao usuário.

### 3. Listagem e Gerenciamento da Coleção
- **Filtros combinados em tempo real:** busca por nome do jogador cruzada com os filtros de figurinhas *já adquiridas* e *desejadas*.
- **Ações rápidas diretamente na lista (`ListView`):**
  - **Alternar status de posse (Check):** marca ou desmarca a figurinha como adquirida na coleção.
  - **Lista de desejos (Coração):** alterna entre figurinha desejada (coração preenchido) e não desejada.
  - **Exclusão segura (Lixeira):** remove o registro do banco de dados SQLite mediante confirmação prévia do usuário.

---

## 🏗️ Arquitetura e Tecnologias

- **Framework:** .NET MAUI (Multi-platform App UI)
- **Linguagem:** C#
- **Banco de Dados:** SQLite (armazenamento local)
- **Padrão de Projeto:** MVC (Model-View-Controller)
- **IDE:** Visual Studio

---

## 🚀 Como Executar o Projeto

1. Clone este repositório:
   ```bash
   git clone [https://github.com/SEU-USUARIO/Album.git](https://github.com/SEU-USUARIO/Album.git)
