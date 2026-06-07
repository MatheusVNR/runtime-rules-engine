# Rules Engine

Imagine que o time comercial decide mudar a política de desconto: clientes gold com pedido, por exemplo, acima de R$800 ganham frete grátis em vez de R$1000. Sem uma solução adequada, isso vira um chamado para o time de dev, um PR, um deploy. Com o motor de regras, é uma chamada de API.

O projeto é um motor de regras de negócio que roda em tempo de execução. As regras ficam cadastradas no banco e são avaliadas sob demanda, qualquer sistema envia um payload JSON e recebe de volta quais regras dispararam e qual ação deve ser tomada. Nenhum redeploy, nenhuma alteração de código.

Exemplos de casos de uso: política de descontos e promoções, elegibilidade de crédito, cálculo de frete, validação de fraude, regras de aprovação em fluxos internos.

## Fluxo básico

**1. Cadastrar as regras do seu domínio**
```json
POST /workflows
{
  "name": "politica-frete",
  "workflowJson": "[{ \"WorkflowName\": \"politica-frete\", \"Rules\": [
    {
      \"RuleName\": \"FreteGratis\",
      \"Expression\": \"input.tier == \\\"gold\\\" && input.total > 800\",
      \"SuccessEvent\": \"frete_gratis\",
      \"ErrorMessage\": \"cliente_nao_elegivel\"
    }
  ]}]"
}
```

**2. Avaliar um evento contra as regras**
```json
POST /evaluate/politica-frete
{ "tier": "gold", "total": 950.00 }
```

**3. Receber o resultado e agir**
```json
{
  "workflowName": "politica-frete",
  "evaluatedAt": "2026-06-07T10:30:00Z",
  "results": [
    { "ruleName": "FreteGratis", "passed": true, "message": "frete_gratis" }
  ]
}
```

O sistema que chamou a API recebe `frete_gratis` e aplica o desconto — sem saber nada sobre a regra em si.

## Stack e decisões técnicas

**Minimal APIs (.NET 10)** — API pequena e com responsabilidade bem definida, controllers seriam estrutura sem propósito aqui.

**RulesEngine da Microsoft** — avalia expressões em runtime sem compilar código novo. A alternativa seria NRules, mais poderoso mas com uma curva maior; para esse escopo o RulesEngine resolve com menos cerimônia.

**SQLite + EF Core** — zero infraestrutura para rodar localmente. A troca para PostgreSQL em produção é só a connection string e o provider, o resto não muda.

**xUnit + WebApplicationFactory** — os testes sobem a aplicação real e fazem chamadas HTTP de verdade, sem mockar camadas. Isso garante que o comportamento testado é o mesmo que vai para produção.

## Rodando localmente

```bash
git clone https://github.com/MatheusVNR/runtime-rules-engine
cd runtime-rules-engine
dotnet run --project RulesEngine.Api
# swagger em http://localhost:5113/swagger
```

## Testes

Apenas rodar um simples:
```bash
dotnet test
```
