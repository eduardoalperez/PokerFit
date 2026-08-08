1-inicio del juego
2-distribucion de 5 cartas
3-envites antes del descarte
4-descarte para mejorar jugada
5-envites despues del descarte
6-mostrar las cartas


1-inicio del juego
el juego se inicializan los jugadores, incluido el crupier
el juego inicializa las cartas y su posición en la baraja aleatoriamente
el juego selecciona el orden de cada jugador aleatoriamente
el juego pasa a la fase de apertura

2-distribucion de 5 cartas y apertura
el juego marca como activos a todos los jugadores
mientras la ronda de apertura no termine:
	el juego asigna las cartas a cada jugador 
	el juego ordena los jugadores seleccionando aleatoriamente al jugador inicial
	por cada jugador:
		si el jugador selecciona apostar
			el juego le indica ingresar la cantidad de la apuesta
			el jugador ingresa la cantidad
		si el jugador selecciona pasar
			el juego marca al jugador como inactivo y lo saca de la ronda

	si todos los jugadores están inactivos
		el juego devuelve lo apostado a cada jugador
		el juego comienza la siguiente ronda
		el juego marca a todos los jugadores como activos
	si hay jugadores activos
		el juego termina la ronda
el juego activa la fase de envite


3-envites antes del descarte
el juego inicializa el envite máximo como cero
el juego marca a todos los jugadores como parte de la ronda, activos y que no han envitado

mientras la ronda de descarte no termine:
	por cada jugador activo en la ronda:
		el juego pregunta al jugador si desea envidar
		si el jugador acepta:
			el juego pide en cuanto va a aumentar su apuesta inicial
			el jugador coloca el aumento de su apuesta inicial que debe ser igual
			o mayor al envite máximo
			el juego actualiza el envite máximo si la cantidad apostada es mayor
			el juego marca al jugador como envitado y activo
						
		si el jugador no acepta:
			si no hay jugadores que han envitado:
				continua con el turno del siguiente jugador
			si hay jugadores que han envitado:
				el juego inactiva al jugador y lo saca de la ronda
				el juego no devuelve la apuesta del jugador
		

	el juego comprueba los jugadores activos y que han alcanzado el envite maximo
	si todos los jugadores están inactivos:
		el juego finaliza la ronda de apuestas
	si solo un jugador esta activo:
		el juego termina la ronda de apuestas
		todo el dinero pasa al jugador que envito y sigue activo
		el juego finaliza la ronda de apuestas
	si todos los jugadores están activos y alcanzaron el envite máximo
		finaliza la ronda de apuestas

el juego pasa a la fase de descartes
	

4-descarte para mejorar jugada
el juego comprueba los jugadores que siguen activos y no se retiraron
el juego marca a todos los jugadores como no preparados
mientras la ronda de descarte no termine:
	por cada jugador activo y no preparado:
		mientras el jugador no este preparado:
			el juego pregunta si descartara:
			si el jugador descarta:
				el juego pregunta que carta de su mano quiere descartar
				el jugador selecciona la carta que descartara
				el juego le entrega otra carta de la baraja
			si el jugador no descarta
				el juego lo marca como preparado
	el juego comprueba los jugadores preparados
	si todos están preparados:
		el juego termina la ronda
el juego comienza la ronda de envites


5-envites después del descarte
se repite el paso 3 con los jugadores que sigan activos
se inicia la fase de mostrar cartas

6-mostrar las cartas
el juego muestra la opción de mostrar cartas
el jugador acepta iniciar la fase
por cada jugador que siga activo:	
	el juego muestra las cartas del jugador
	el juego verifica si tiene la mano ganadora
	si la tiene:
		el juego le asigna todo lo apostado
	si no la tiene:
		el juego le quita lo apostado
el juego pregunta si inicia otra ronda
si el usuario elije que si: 
	el juego inicia la fase 1 nuevamente
si el usuario elije que no:
	el juego regresa al menu principal









