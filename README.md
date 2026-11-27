# 📱 Prova II - Programação de Dispositivos Móveis: Gestão de Livros (.NET MAUI + SQLite + GPS)



## 📖 Sobre o Projeto

Aplicação multiplataforma desenvolvida em **.NET 10 MAUI** para a **Prova Final (Prova II)** da disciplina de **Programação de Dispositivos Móveis (CBTPRDM — ADS 671)** no Instituto Federal de Educação, Ciência e Tecnologia de São Paulo (IFSP — Campus Cubatão). O sistema realiza o gerenciamento completo (CRUD) de um acervo de livros com persistência local em **SQLite**, busca instantânea, validação rigorosa com máscara de ISBN e módulo interativo de **geolocalização em tempo real** com mapa integrado, geocodificação reversa e telemetria de coordenadas.



## 🎯 Requisitos da Prova II e Diferenciais Implementados

1. **Cadastro Completo de Livros (`SQLite`):** Persistência local assíncrona contendo `Nome do Livro`, `Nome do Autor`, `E-mail do Autor`, `ISBN` e `DataCadastro`, armazenada de forma segura em `FileSystem.AppDataDirectory` (`prova2_livros.db3`).

2. **Operações CRUD e Integridade de Dados:**

   - Criação, visualização detalhada, edição e exclusão com diálogo de confirmação.

   - Validação precisa campo a campo com destaque visual em borda vermelha e redirecionamento automático de foco (`.Focus()`).

   - **Máscara automática de ISBN em tempo real** (`###-##-####-###-#`) com contador de dígitos, validação de formato ISBN-10/ISBN-13 e **trava de unicidade normalizada** que impede cadastros duplicados independentemente de hífens ou espaços.

3. **Interface Clean e Experiência do Usuário (Layout):**

   - Design System editorial (*Slate & Indigo*) estruturado com `Grid`, `Border`, `CollectionView`, avatares coloridos por livro, badges de ISBN e botão flutuante (`+`).

   - Customização de *Handlers* nativos (`EntryHandler.Mapper`) no Windows e Android para remover bordas e sublinhados padrão de foco.

   - Busca instantânea por título, autor ou ISBN (com ou sem hífens) e alternância entre ordenação alfabética (`Todos A–Z`) e cronológica (`Recentes`).

   - Tela de detalhes com cópia rápida de e-mail e ISBN para a área de transferência (`Clipboard`).

4. **Localização Atual com Mapa Interativo e Telemetria (Nota Máxima):**

   - Acesso direto pelo botão de mapa no cabeçalho da tela inicial.

   - Consumo dos sensores nativos do dispositivo (`Microsoft.Maui.Devices.Sensors.Geolocation`) com solicitação de permissões em tempo de execução, oferecendo consulta de **Última Localização** e **Posição Atual (GPS)** com exibição de endereço aproximado (geocodificação reversa), Latitude, Longitude, Precisão (em metros) e Provedor.

   - Renderização cartográfica via **Leaflet.js** em `WebView` sem dependência de chaves proprietárias, com alternância entre camadas **Rua**, **Satélite** e **Híbrido**, círculo de precisão e botão para abrir a coordenada no aplicativo de mapas nativo do sistema (`Map.Default.OpenAsync`).

5. **Tela de Créditos:** Acesso dedicado pelo cabeçalho apresentando a identificação institucional e os integrantes da dupla.



## 🏛️ Arquitetura da Solução (`Prova2Livros`)

```text

Prova2Livros/

├── Prova2Livros.sln

├── README.md

├── .gitignore

│

└── Prova2Livros/

    ├── Models/

    │   └── Livro.cs                      # Entidade SQLite, formatação de ISBN e paleta de avatar

    ├── Services/

    │   └── DatabaseService.cs            # CRUD assíncrono, máscara/normalização e unicidade de ISBN

    ├── Views/

    │   ├── LivrosPage.xaml / .cs         # Home: listagem, busca, abas, FAB +, Mapa e Créditos

    │   ├── LivroFormPage.xaml / .cs      # Cadastro/Edição com máscara ISBN e validação por campo

    │   ├── LivroDetalhePage.xaml / .cs   # Detalhes do livro, ações rápidas e cópia

    │   ├── LocalizacaoPage.xaml / .cs    # Mapa interativo Leaflet, geocodificação e telemetria GPS

    │   └── CreditosPage.xaml / .cs       # Identificação institucional e autores

    ├── Resources/

    │   ├── Raw/

    │   │   └── mapa.html                 # Motor Leaflet (Rua, Satélite e Híbrido)

    │   └── Styles/

    │       ├── Colors.xaml               # Tokens de cores do Design System

    │       └── Styles.xaml               # Estilos globais dos controles MAUI

    ├── Platforms/

    │   └── Android/

    │       └── AndroidManifest.xml       # Permissões de Internet e Localização (Fine/Coarse)

    ├── App.xaml / App.xaml.cs            # Inicialização CreateWindow (.NET 10)

    ├── AppShell.xaml / AppShell.xaml.cs  # Registro de rotas Shell

    ├── MauiProgram.cs                    # Handlers nativos, fontes e Injeção de Dependência

    └── Prova2Livros.csproj               # Dependências (.NET 10 MAUI e SQLite)

```



## 🗄️ Modelo de Dados (`SQLite`)



O banco local `prova2_livros.db3` é criado automaticamente na primeira execução contendo a tabela `Livros`:



| Coluna | Tipo C# | Restrição | Descrição |

|--------|---------|-----------|-----------|

| **Id** | `int` | `PrimaryKey, AutoIncrement` | Identificador único do registro |

| **Nome** | `string` | `NotNull, MaxLength(150)` | Título do livro |

| **Autor** | `string` | `NotNull, MaxLength(120)` | Nome completo do autor |

| **EmailAutor** | `string` | `NotNull, MaxLength(150)` | E-mail de contato do autor |

| **Isbn** | `string` | `NotNull, MaxLength(30), Único` | Código ISBN-10 ou ISBN-13 armazenado no padrão formatado e validado por unicidade |

| **DataCadastro** | `DateTime` | — | Data e hora do registro no dispositivo |



## 🚀 Como Executar o Projeto



### 1. Pré-requisitos

- **Visual Studio 2026** (ou Visual Studio 2022 atualizado) com a carga de trabalho **Desenvolvimento de interface do usuário de aplicativo multiplataforma do .NET (.NET MAUI)** instalada.

- SDK **.NET 10.0**.



### 2. Execução no Windows ou Emulador Android

1. Clone este repositório e abra a solução `Prova2Livros` no Visual Studio.

2. Restaure os pacotes NuGet automaticamente no primeiro build (ou via **Compilação > Recompilar Solução**).

3. Na barra superior, selecione o perfil de destino desejado:

   - **Windows Machine** (`net10.0-windows10.0.19041.0`) — certifique-se de que os *Serviços de Localização* estejam ativados em *Configurações > Privacidade e segurança > Localização*.

   - **Android Emulator** (`net10.0-android`) — ao abrir a tela de mapa, aprove a permissão de localização; para simular pontos no emulador, utilize **Extended Controls (`...`) > Location > Set Location**.

4. Pressione **`F5`** para compilar e iniciar a aplicação.



## 👨‍💻 Autores

**Stiven Richardy Silva Rodrigues**  
*Estudante de Análise e Desenvolvimento de Sistemas | IFSP — Campus Cubatão*  



**Guilherme Mendes de Sousa**  
*Estudante de Análise e Desenvolvimento de Sistemas | IFSP — Campus Cubatão*  
GitHub: [@Guilh3rme-M3ndes](https://github.com/Guilh3rme-M3ndes)



## 📚 Referências

- Material Didático das Aulas 01 a 08 e Enunciado da Prova Final — Prof. Me. Wellington Tuler Moraes (CBTPRDM — IFSP Campus Cubatão).

- Documentação Oficial Microsoft: [.NET Multi-platform App UI (.NET MAUI)](https://learn.microsoft.com/pt-br/dotnet/maui/), SQLite Local Databases, Geocoding e Geolocation Sensors.

- Biblioteca de Mapas Interativos: [Leaflet.js](https://leafletjs.com/).
