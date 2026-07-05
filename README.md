# Controle de Pit Stop - Oficina

Este é um sistema de console desenvolvido em C# para gerenciar o estoque de peças e as requisições de paradas de box (Pit Stop) de uma equipe de corrida.

## 🚀 Funcionalidades

- **Menu Administrativo:**
    - Listagem completa do inventário atualizado.
    - Consulta de peças por código com alertas visuais de estoque crítico (abaixo de 4 unidades).
    - Entrada/reabastecimento de estoque.
    - Relatório geral com o faturamento do dia (créditos gastos e requisições atendidas).

- **Requisição de Pit Stop:**
    - Escolha do carro a ser atendido.
    - Adição de múltiplas peças no mesmo pedido com baixa automática no estoque.
    - Orçamento dinâmico baseado no tipo de parada (Parada de emergência com +20% de taxa ou Parada planejada com 5% de desconto).
    - Opção de cancelamento do pedido com estorno automático das peças para o estoque.
    - Geração de Manifesto final detalhado.

## 🛠️ Detalhes Técnicos

Por fins educacionais e restrições de design do projeto, o sistema foi desenvolvido **sem o uso de classes customizadas (POO)**. Toda a persistência em memória e a sincronia dos dados dos produtos (Código, Nome, Quantidade e Custo) foram estruturadas estritamente através do gerenciamento de **listas paralelas** nativas do C#.
