# 001 - AddMoney: segurança do saldo e feedback

**Prioridade:** P1  
**Área:** AddMoney  
**Situação:** Concluída e validada manualmente no jogo.

## Contexto

O comando de adição de dinheiro não deve aceitar valores inválidos nem apresentar mensagens incorretas quando o jogador ou o estado do saldo não estiver disponível.

## Requisitos

- Validar se o jogador de destino está disponível antes de alterar o saldo.
- Aceitar somente valores positivos; rejeitar zero e valores negativos com uma mensagem útil.
- Evitar estouro de inteiro e definir o comportamento ao atingir o limite de saldo suportado pelo jogo.
- Se o jogo limitar o saldo, informar o valor efetivamente adicionado, não apenas o valor solicitado.
- Manter a análise dos argumentos e as mensagens consistentes com o sistema de localização do mod.

## Critérios de aceitação

- [x] Testes automatizados cobrem jogador ausente, entrada malformada, zero, valor negativo, valor normal, valor muito alto e valores próximos ao limite.
- [x] Entradas inválidas não alteram o saldo.
- [x] O feedback lógico corresponde exatamente à alteração realizada.
- [x] Os usos válidos existentes do comando continuam funcionando.
- [x] Mensagens HUD, logs e fluxo integrado confirmados dentro do Stardew Valley.

## Implementação

- `MoneyAdditionCalculator` calcula o valor permitido sem exceder `int.MaxValue`, rejeita valores menores ou iguais a zero e identifica saldo indisponível ou já limitado.
- `MoneyAdditionProcessor` calcula o novo saldo e o valor efetivamente adicionado sem depender das APIs do jogo.
- `MoneyAdditionEventProcessor` concentra as condições de entrada do evento (mundo pronto e tecla configurada) e delega o processamento do saldo.
- O manipulador `OnButtonPressed` aplica o novo saldo retornado pelo processador e apresenta no HUD o valor efetivamente adicionado. Também registra avisos para valores inválidos, jogador indisponível e saldo no limite, e informa quando a adição foi truncada pela capacidade restante.
- `ConfigLoader` captura falhas ao ler `config.json`, registra o erro, restaura os valores padrão e persiste uma configuração válida.
- `ConfigUtils.Normalize` preserva os valores configurados para que quantias inválidas sejam rejeitadas com feedback no momento da ação, em vez de serem silenciosamente corrigidas.
- As mensagens de erro são fornecidas pelo sistema de localização do AddMoney.

## Testes automatizados

O projeto `tests/AddMoney.Tests` cobre as regras isoladas de cálculo e processamento, as condições de entrada do evento e a recuperação de configuração. Os testes de configuração usam Newtonsoft.Json para exercitar JSON válido, JSON malformado e propriedade com tipo incompatível, verificando o registro do erro e a gravação dos valores padrão.

**Resultado registrado:** 25 de 25 testes automatizados aprovados.

A cobertura automatizada valida as decisões e os resultados calculados, mas não executa o mod pelo SMAPI nem comprova a apresentação visual das mensagens dentro do jogo.

## Validação manual

Validação manual concluída no Stardew Valley, conforme confirmação do responsável pelo projeto. Os cenários previstos foram executados e aprovados.

### Checklist

- [x] Adição normal.
- [x] Tecla diferente da configurada.
- [x] Valor zero.
- [x] Valor negativo.
- [x] Valor acima da capacidade restante.
- [x] Saldo já no limite.
- [x] JSON sintaticamente inválido.
- [x] Tipo incompatível na configuração.
- [x] Mensagens HUD e logs.

### Cenário 1: Adição normal

Configuração:

```json
{
  "ButtonToAddMoney": "G",
  "GoldToAdd": 1000
}
```

- Entre em uma fazenda com 500 ou mais de ouro.
- Anote o saldo.
- Pressione G uma vez.

Esperado: saldo aumentado em exatamente 1.000 ouros e mensagem de sucesso no HUD informando esse valor.

### Cenário 2: Tecla diferente da configurada

- Mantenha a configuração anterior.
- Pressione outra tecla, por exemplo H.

Esperado: saldo inalterado e nenhuma mensagem do AddMoney.

### Cenário 3: Valor zero

Altere `GoldToAdd` para `0`.

- Inicie o jogo.
- Pressione G.

Esperado: saldo inalterado, mensagem de erro informando que o valor precisa ser positivo e registro de aviso no log do SMAPI.

### Cenário 4: Valor negativo

Altere `GoldToAdd` para `-500`.

- Inicie o jogo.
- Pressione G.

Esperado: mesmo comportamento do cenário anterior. Nenhum ouro deve ser removido.

### Cenário 5: Valor maior que a capacidade restante

Configure:

```json
{
  "ButtonToAddMoney": "G",
  "GoldToAdd": 2147483647
}
```

- Entre com um saldo positivo.
- Pressione G.

Esperado: o saldo não ultrapassa 2147483647. A mensagem HUD informa somente o valor efetivamente adicionado, e não o valor solicitado.

### Cenário 6: Saldo já no limite

Continue a partir do cenário anterior, depois de atingir o limite.

- Pressione G novamente.

Esperado: saldo inalterado e mensagem informando que a carteira atingiu o limite suportado.

### Cenário 7: JSON sintaticamente inválido

Com o jogo fechado, altere `config.json` para:

```json
{
  "ButtonToAddMoney": "G",
  "GoldToAdd":
}
```

O valor ausente torna o JSON inválido.

- Inicie o jogo.
- Verifique o log do SMAPI.
- Confira o conteúdo do `config.json` recriado.

Esperado: o mod não deve falhar ao carregar por causa dessa configuração. Deve registrar o erro, restaurar os valores padrão e gerar uma configuração válida.

### Cenário 8: Tipo incompatível na configuração

Configure:

```json
{
  "ButtonToAddMoney": "G",
  "GoldToAdd": "valor-invalido"
}
```

Esperado: recuperação para os valores padrão, registro do erro no log e funcionamento normal do mod após carregar.

### Cenário 9: Verificação visual do HUD

Repita os cenários 1, 3, 5 e 6 prestando atenção às mensagens.

Confira:

- Sucesso com a quantidade efetivamente adicionada.
- Erros com apresentação visual diferente da mensagem de sucesso.
- Ausência de mensagens de sucesso quando nenhuma alteração aconteceu.
- Texto correto no idioma configurado.
