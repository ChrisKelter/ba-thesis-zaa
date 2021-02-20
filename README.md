# Zentraler Authentifizierungs- und Authorisierungsserver
![ZAA Logo](logo/zaa.svg "ZAA")
## Beschreibung

Das Ziel dieser Arbeit ist es einen zentralen Authenifizierungs- und Authorisierungsservice zu entwickeln, dessen Hauptaufgabe es ist, Benutzeridentitäten inklusive Kennwörter zu sichern und zu verwalten.

Über eine Webanwendung sollen Produkte und Benutzer angelegt und bearbeitet werden können. Nachdem ein Benutzer angelegt wurde, soll sich dieser sofort mithilfe des Authenifizierungsservices an den zugewiesenen Produkten anmelden können.

Basierend auf standardisierten Protokollen und Konzepten werden Schnittstellen zur Verfügung gestellt, um den Zentralen Authenifizierungs- und Authorisierungsservice mit den angelegten Produkten ansprechen zu können.

*Die Bachelorarbeit erfolgt in Zusammenarbeit mit der Firma InfPro.*

## Sotware Stack
*  Backend: .net5 Framework
    * ORM: Entitiy Framework
    * REST: ASP.net (Core) 5
    * REST Documentation: Swagger UI
    * Tests: NUnit 3.17
*  Frontend: Angular 11+
    * Komponenten: Google Material