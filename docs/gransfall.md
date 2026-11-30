# Gränsfall i PriceCalculator

## Värden jag testar

- 0 sekunder: priset ska bli 10 kr eftersom ingen minut har påbörjats och bara upplåsningsavgiften ska betalas.
- 1 sekund: priset ska bli 12,50 kr eftersom den första minuten har påbörjats.
- 59 sekunder: priset ska bli 12,50 kr eftersom tiden fortfarande ligger inom den första påbörjade minuten.
- 60 sekunder: priset ska bli 12,50 kr eftersom resan är exakt en minut lång.
- 61 sekunder: priset ska bli 15 kr eftersom den andra minuten har påbörjats.
- 120 sekunder: priset ska bli 15 kr eftersom resan är exakt två minuter lång.
- 121 sekunder: priset ska bli 17,50 kr eftersom den tredje minuten har påbörjats.
- 5 760 sekunder: priset ska bli 250 kr eftersom 96 minuter når pristaket exakt.
- 5 761 sekunder: priset ska bli 250 kr eftersom priset annars skulle gå över taket.

## Varför de är intressanta

- 0 och 1 sekund ligger på varsin sida om gränsen där den första minuten börjar kosta.
- 59, 60 och 61 sekunder ligger precis före, på och efter gränsen mellan den första och andra minuten.
- 120 och 121 sekunder kontrollerar att samma avrundning fungerar vid nästa minutgräns.
- 5 760 och 5 761 sekunder kontrollerar priset precis på och över pristaket.
- Negativ tid täcks av testet från övning 1, där -1 sekund ska kasta `ArgumentOutOfRangeException`.