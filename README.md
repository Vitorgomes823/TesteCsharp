# Identificador de Palíndromos - Solução Técnica

> **Teste Técnico - Codenapp**  
> Implementação de algoritmo para identificação de palíndromos em C# com arquitetura limpa, performance O(n) e cobertura completa de testes.

---

## 📋 Descrição do Problema

Implementar uma solução para identificar se uma string é um palíndromo, seguindo os requisitos:

- **Palíndromo:** palavra ou frase que se lê igual de trás para frente
- **Ignorar:** espaços, caracteres especiais, pontuação, acentos e diferenças de case
- **Complexidade:** O(n) em tempo e espaço
- **Validação:** tratamento robusto de entradas inválidas com mensagens instrutivas

---

## 🏗️ Arquitetura da Solução

### Estrutura do Projeto (KISS)

```
PalindromoSolution/
├── PalindromoChecker.cs       ← Classe única com toda a lógica de negócio
├── Program.cs                  ← Interface interativa de demonstração
└── PalindromoSolution.Tests/
    └── PalindromoCheckerTests.cs  ← 54 testes unitários xUnit
```

### Design Principles

| Princípio | Aplicação |
|-----------|-----------|
| **KISS** | Classe estática única, sem abstrações desnecessárias |
| **SRP** | Métodos privados com responsabilidade única: `ValidarEntrada`, `NormalizarTexto`, `VerificarPalindromo` |
| **Performance** | Algoritmo O(n) com dois ponteiros, sem alocação extra |
| **Clean Code** | Nomes descritivos, código autoexplicativo, sem comentários redundantes |

---

## ⚡ Algoritmo O(n) - Dois Ponteiros

### Complexidade

- **Tempo:** O(n) — percorre a string uma vez
- **Espaço:** O(1) extra — apenas dois índices inteiros
- **Sem `Reverse()`** — evita criar nova string/coleção

### Implementação

```csharp
private static bool VerificarPalindromo(string texto)
{
    int esquerda = 0;
    int direita = texto.Length - 1;

    while (esquerda < direita)
    {
        if (texto[esquerda] != texto[direita])
            return false;

        esquerda++;
        direita--;
    }

    return true;
}
```

---

## 🔧 Normalização de Texto

A normalização remove todos os elementos que não são essenciais para a verificação:

| Elemento | Tratamento |
|----------|------------|
| **Acentos** | Removidos via `NormalizationForm.FormD` + `UnicodeCategory.NonSpacingMark` |
| **Pontuação** | Ignorada (`char.IsLetterOrDigit` filtra) |
| **Espaços** | Ignorados (não são letras/dígitos) |
| **Case** | Convertido para lowercase (`ToLowerInvariant`) |
| **Números** | Preservados e verificados como parte do palíndromo |

**Exemplo de fluxo:**
```
Input:    "Róma, me têm amor!"
          ↓ Remover acentos
          "Roma, me tem amor!"
          ↓ Filtrar letras/dígitos + lowercase
Normalizado: "romametemamor"
          ↓ Verificar palíndromo
Resultado: ✅ True
```

---

## 🛡️ Tratamento de Erros

Validações com mensagens instrutivas para o usuário:

| Entrada Inválida | Exceção | Mensagem Instrutiva |
|------------------|---------|---------------------|
| `null` | `ArgumentException` | "O valor não pode ser nulo. Por favor, forneça uma palavra ou frase para verificar." |
| `""` (vazio) | `ArgumentException` | "O texto não pode estar vazio. Por favor, digite uma palavra ou frase." |
| `"   "` (apenas espaços) | `ArgumentException` | "O texto contém apenas espaços. Por favor, forneça uma palavra ou frase com conteúdo." |
| `"!!!"` (apenas pontuação) | `ArgumentException` | "O texto não contém letras ou números válidos. Por favor, forneça uma palavra ou frase com conteúdo alfabético ou numérico." |

---

## 🧪 Testes Unitários

**Total: 54 testes** cobrindo todos os cenários:

### Cobertura

| Categoria | Quantidade | Exemplos |
|-----------|------------|----------|
| **Palíndromos simples** | 8 | `"Arara"`, `"Ovo"`, `"a"` |
| **Frases com espaços** | 7 | `"Roma me tem amor"`, `"Socorram me subi no onibus em marrocos"` |
| **Com acentos** | 2 | `"Arará"`, `"Aráara"` |
| **Com pontuação** | 4 | `"Roma, me tem amor!"` |
| **Com números** | 6 | `"12321"`, `"1Arara1"`, `"a1b2b1a"` |
| **Não-palíndromos** | 11 | `"Casa"`, `"1234"`, `"Hello World"` |
| **Edge cases - Exceções** | 16 | `null`, `""`, `"   "`, `"!!!"` |

### Execução dos Testes

```bash
cd /home/vitor/TesteCsharp
dotnet test PalindromoSolution.Tests
```

**Resultado esperado:**
```
Aprovado! – Com falha: 0, Aprovado: 54, Ignorado: 0, Total: 54
```

---

## 🚀 Como Executar

### Pré-requisitos

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) ou superior

### Executar o Programa Interativo

```bash
cd PalindromoSolution
dotnet run
```

**Interação:**
```
=== Verificador de Palíndromos ===
Digite 'sair' para encerrar

Digite uma palavra ou frase: Arará
✅ É um palíndromo!

Digite uma palavra ou frase: 1234
❌ Não é um palíndromo.

Digite uma palavra ou frase: !!!
⚠️ ERRO: O texto não contém letras ou números válidos...

Digite uma palavra ou frase: sair
```

---

## 📊 Decisões Técnicas

### Por que `char.IsLetterOrDigit` e não `char.IsLetter`?

Inicialmente usamos `char.IsLetter`, mas isso causava um **bug crítico**: entradas como `"123"` ou `"!!!"` eram normalizadas para string vazia e retornavam `true` (toda string vazia é trivialmente um palíndromo). 

A correção para `char.IsLetterOrDigit` garante que:
- Números são considerados na verificação (`"12321"` → `true`, `"1234"` → `false`)
- Entradas com apenas pontuação/símbolos lançam exceção apropriada

### Por que não usar `Reverse()`?

`Reverse()` cria uma nova coleção/string, consumindo O(n) de memória adicional. O algoritmo de dois ponteiros opera in-place com O(1) de espaço extra, sendo mais eficiente para grandes entradas.

### Por que classe estática?

A lógica de palíndromo é **stateless** — não mantém estado entre chamadas. Uma classe estática é apropriada para este caso de uso simples, seguindo o princípio KISS.

---

## ✨ Exemplos de Uso

```csharp
using PalindromoSolution;

// Palavras simples
PalindromoChecker.EhPalindromo("Arara");        // true
PalindromoChecker.EhPalindromo("Ovo");          // true

// Frases com normalização
PalindromoChecker.EhPalindromo("Roma me tem amor");     // true
PalindromoChecker.EhPalindromo("Roma, me tem amor!");   // true
PalindromoChecker.EhPalindromo("Arará");                // true (acento removido)

// Com números
PalindromoChecker.EhPalindromo("12321");       // true
PalindromoChecker.EhPalindromo("1234");        // false
PalindromoChecker.EhPalindromo("1Arara1");     // true

// Erros
PalindromoChecker.EhPalindromo(null);           // ArgumentException
PalindromoChecker.EhPalindromo("");             // ArgumentException
PalindromoChecker.EhPalindromo("   ");          // ArgumentException
PalindromoChecker.EhPalindromo("!!!");         // ArgumentException
```

---

## 📁 Estrutura de Arquivos

```
/home/vitor/TesteCsharp/
├── README.md                                    ← Este arquivo
├── PalindromoSolution/
│   ├── PalindromoChecker.cs                   ← Implementação principal
│   ├── Program.cs                             ← Demonstração interativa
│   └── PalindromoSolution.csproj
└── PalindromoSolution.Tests/
    ├── PalindromoCheckerTests.cs              ← Testes unitários xUnit (54 testes)
    └── PalindromoSolution.Tests.csproj
```

---

## 🎯 Conclusão

Esta solução demonstra:

- ✅ **Algoritmo eficiente:** O(n) tempo, O(1) espaço extra
- ✅ **Código limpo:** KISS, nomes descritivos, sem comentários desnecessários
- ✅ **Tratamento robusto de erros:** Mensagens instrutivas para o usuário
- ✅ **Testes completos:** 54 cenários cobertos
- ✅ **Extensibilidade:** Fácil de modificar ou adicionar novas regras de normalização

**Status:** ✅ Completo e testado  
**Autor:** Implementado para teste técnico Codenapp
