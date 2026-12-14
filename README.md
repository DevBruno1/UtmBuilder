UtmBuilder

Biblioteca em C#/.NET para gerar e interpretar URLs com parâmetros UTM (Urchin Tracking Module), usados para rastrear a origem do tráfego em campanhas de marketing.

📚 Projeto acadêmico: desenvolvido durante o curso de Fundamentos da Orientação a Objetos do balta.io. O objetivo foi praticar modelagem de domínio, Value Objects, validações e testes unitários.

🎯 O que o projeto faz

A partir de uma URL e de dados de campanha, o projeto monta a URL rastreável:

https://site.com/produto?utm_source=instagram&utm_medium=social&utm_campaign=black-friday

Ele também faz o caminho contrário: recebe uma URL com UTM e converte de volta para objeto.

Parâmetros suportados
Parâmetro	Obrigatório	Descrição
utm_source	✅	Origem do tráfego (google, instagram, newsletter)
utm_medium	✅	Meio (cpc, social, email)
utm_campaign	✅	Nome da campanha
utm_id	❌	Identificador da campanha
utm_term	❌	Palavra-chave paga
utm_content	❌	Diferencia anúncios ou links da mesma campanha
💻 Exemplo de uso
csharp
var utm = new Utm(
    new Url("https://site.com/produto"),
    new Campaign("instagram", "social", "black-friday"));

// Conversão implícita para string
string url = utm;
// https://site.com/produto?utm_source=instagram&utm_medium=social&utm_campaign=black-friday

// Conversão implícita de string para Utm
Utm parsed = "https://site.com/produto?utm_source=instagram&utm_medium=social&utm_campaign=black-friday";
🧱 Conceitos aplicados
Value Objects: Url e Campaign representam conceitos do domínio, não tipos primitivos soltos. Cada um valida a si mesmo na criação, então não existe um objeto em estado inválido.
Fail fast: se a URL ou os campos obrigatórios forem inválidos, uma exceção é lançada imediatamente (InvalidUrlException, InvalidCampaignException).
Exceções customizadas: deixam o erro explícito e específico do domínio, em vez de um ArgumentException genérico.
Operadores implícitos: permitem converter Utm ⇄ string de forma natural, sem métodos auxiliares.
Testes unitários: cobrem os cenários válidos e inválidos de cada objeto.
📁 Estrutura
UtmBuilder/
├── Utm.Core/
│   ├── Utm.cs
│   ├── ValueObjects/
│   │   ├── Url.cs
│   │   ├── Campaign.cs
│   │   └── Exceptions/
│   │       ├── InvalidUrlException.cs
│   │       └── InvalidCampaignException.cs
└── Utm.Core.Tests/
🚀 Como executar

Pré-requisito: .NET SDK [versão]

bash
git clone https://github.com/DevBruno1/UtmBuilder.git
cd UtmBuilder
dotnet build
dotnet test
