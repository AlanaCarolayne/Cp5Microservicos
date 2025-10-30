# 📘 Sistema de Gestão de Estoque
 
Descrição do Projeto: 

Este projeto implementa um Sistema de Gestão de Estoque com foco em controle de produtos perecíveis e não perecíveis, movimentações de entrada e saída, e relatórios de estoque.  
O sistema foi desenvolvido em etapas que cobrem desde a modelagem de domínio até as validações e tratamento de erros via API.

---

 Regras de negócio: 

- Produtos perecíveis devem conter lote e data de validade.  
- Não é permitida movimentação com quantidade negativa.  
- Ao registrar saída, o sistema verifica se há estoque suficiente.  
- Produtos com quantidade abaixo do mínimo geram alerta automático.  
- Movimentações de produtos vencidos não são permitidas.  
- O saldo do estoque é atualizado automaticamente após cada movimentação.  
- O valor total do estoque é calculado (quantidade × preço unitário).  
- O sistema lista produtos que vencem em até 7 dias.

---

Dados: 

**Produto**

- sku: String (único)  
- nome: String  
- categoria: Enum (PERECIVEL, NAO_PERECIVEL)  
- precoUnitario: int  
- qtd: int  
- data: date  

**MovimentacaoEstoque**

- tipo: Enum (ENTRADA, SAIDA)  
- quantidade: Integer  
- dataMovimentacao: date  
- lote: String (apenas para perecíveis)  
- dataValidade: date (apenas para perecíveis)  

---

Exemplos de Requisições API

Cadastro de Produto  
POST /api/produtos  
Content-Type: application/json

```json
{
  "sku": "PRD001",
  "nome": "Leite Integral",
  "categoria": "PERECIVEL",
  "precoUnitario": 5.50,
  "quantidadeMinima": 10,
  "dataValidade": "2025-11-10",
  "lote": "L123"
}
```

Movimentação de Entrada  
POST /api/movimentacoes  
Content-Type: application/json

```json
{
  "tipo": "ENTRADA",
  "skuProduto": "PRD001",
  "quantidade": 20,
  "lote": "L123",
  "dataValidade": "2025-11-10"
}
```

Movimentação de Saída  
POST /api/movimentacoes  
Content-Type: application/json

```json
{
  "tipo": "SAIDA",
  "skuProduto": "PRD001",
  "quantidade": 5
}
```

---

Relatórios Disponíveis  

- **Produtos com estoque abaixo do mínimo**  
GET /api/relatorios/estoque-baixo  

- **Produtos que vencerão em até 7 dias**  
GET /api/relatorios/produtos-7-dias  

- **Valor total do estoque**  
GET /api/relatorios/valor-total  

---

 Como Executar o Projeto

```bash
git clone <URL_DO_REPOSITORIO>
cd sistema-estoque
mvn spring-boot:run
```

## 👩‍💻 Autoras

Alana Carolayne Moreira Siqueira RM: 552261

Ana Júlia Henriques Neves RM: 98263

FIAP - 3SIS - 2025
