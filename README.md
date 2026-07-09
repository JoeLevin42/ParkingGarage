This system supposed to help manage the aprking garage in Tel aviv

the workfolow is:
costumer need to choose car
then the service like create new order or enter right now or exit
then the flow is started thorught the System Manager - Paracking mangaer 

The important classes:

Vechile -
abstract calss for define type of vechile
	-Car (son class)
	-Motorcycle(son class)
	-DisabledCar(sonClass)
ParkingManager -
	the orchestructor that manages all the program he depands eveything

-Validation-
	Input validaion -
	validates the input that the user enters

-GarageRepository:
	-The repository of the vechile objects that sign the garage

-Order 
	object for every order 
	PreOrderVAlidation - this is validate the preorder proccess

-Logger -
	This is logger that logs to the console

-PaymentMethod
	-services of payments
		credit card
		cash


The main Flow:
	user choose the vechile type
	giving his id
	the user choose the option he wnat
	-like pre order 
	- or enter right now
	- if it exists so its giving the amount to pay
	- and the the procees ends


	



