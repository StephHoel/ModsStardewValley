# 002 - AddMoney: consistência entre configuração e Nexus

**Prioridade:** P2  
**Área:** AddMoney  
**Situação:** Planejamento atualizado; implementação pendente.

## Contexto

O valor padrão observado no código para `GoldToAdd` é `100000`, enquanto a descrição publicada no Nexus foi relatada como “100.00 Gold”. A unidade ou a formatação pode estar inconsistente.

O AddMoney trabalha com valores inteiros de ouro, pois a propriedade `GoldToAdd` utiliza o tipo `int`. Não existe suporte a frações de ouro. A configuração e o menu do Generic Mod Config Menu (GMCM) precisam deixar esse comportamento explícito e impedir valores fora do intervalo suportado.

## Requisitos

### Valor, unidade e documentação

- Confirmar a unidade e o valor padrão pretendidos com base na implementação e no histórico de versões.
- Manter o valor padrão em `100000` (100.000 ouros).
- Alinhar o valor padrão da configuração, a descrição exibida no jogo, o README, o changelog e a descrição no Nexus.
- Explicar em todos os canais relevantes que o valor representa ouro inteiro, sem casas decimais ou conversão monetária.
- Não alterar silenciosamente configurações já existentes dos jogadores, exceto pelo tratamento da parte fracionária definido nesta especificação.

### Precisão e validação da configuração

- Não permitir a adição de valores decimais: o mod deve operar exclusivamente com quantidades inteiras de ouro.
- Quando `GoldToAdd` for informado como número decimal no arquivo `config.json`, ignorar a parte fracionária e utilizar somente a parte inteira. Exemplo: `123.99` deve ser interpretado como `123`, e não como `123.99` nem rejeitado apenas por conter casas decimais.
- O tratamento deve ocorrer de forma previsível durante a leitura da configuração, sem alterar outros campos válidos do jogador.
- Valores inteiros negativos e zero continuam sujeitos à validação já existente no fluxo de adição: não devem alterar o saldo e devem gerar o feedback apropriado.
- Valores que não possam ser representados pelo tipo `int` não podem causar overflow nem resultar em uma quantia incorreta; a recuperação deve seguir uma regra explícita e segura, preservando a inicialização do mod e registrando o problema.

### Limite do GMCM

- O campo `GoldToAdd` no Generic Mod Config Menu deve aceitar somente valores inteiros dentro do intervalo representável pelo tipo `int`.
- Definir `int.MaxValue` como limite máximo do campo no GMCM.
- Impedir que o usuário informe ou salve pelo GMCM um valor superior a `2147483647`.
- Garantir que a validação do limite não altere indevidamente valores válidos já existentes no arquivo de configuração.
- A validação do GMCM não substitui a proteção do processamento do saldo, que deve continuar respeitando a capacidade restante da carteira.

## Critérios de aceitação

- O valor padrão é descrito sem ambiguidades em todos os canais como 100.000 ouros inteiros.
- Arquivos de configuração existentes preservam seus valores inteiros válidos.
- Uma configuração com `"GoldToAdd": 123.99` é carregada utilizando `123`.
- A parte fracionária é descartada, sem arredondamento: por exemplo, `123.99` resulta em `123`.
- Valores zero e negativos continuam sem adicionar ouro e apresentam o feedback definido pela implementação.
- Valores fora do intervalo de `int` são tratados com segurança, sem crash, overflow ou alteração incorreta do saldo.
- O GMCM não permite configurar um valor superior a `int.MaxValue` e aceita `int.MaxValue` como limite superior.
- O processamento continua impedindo que o saldo ultrapasse `int.MaxValue`, mesmo quando o valor solicitado é válido e maior que a capacidade restante.
- Exemplos da documentação correspondem ao comportamento real do comando e da configuração.
- README, manifesto, changelog e descrição preparada para o Nexus comunicam corretamente a unidade, o valor padrão e a ausência de suporte a decimais.
- A descrição externa do Nexus é atualizada manualmente e conferida; essa etapa não é considerada concluída apenas pela alteração dos arquivos do repositório.

## Testes esperados

- Leitura de configuração com valor inteiro positivo.
- Leitura de configuração com valor decimal positivo, verificando descarte da parte fracionária sem arredondamento.
- Leitura de configuração com valor decimal negativo, verificando a regra de descarte e a validação posterior de valores não positivos.
- Leitura de configuração com valor acima de `int.MaxValue` e abaixo de `int.MinValue`, verificando recuperação segura e log.
- Configuração do GMCM com valores mínimo, máximo e tentativa de valor acima de `int.MaxValue`.
- Regressão para garantir que a adição e a proteção contra estouro do saldo continuam funcionando.
