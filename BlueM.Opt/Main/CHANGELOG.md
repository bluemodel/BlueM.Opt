BlueM.Opt Release Notes
=======================

Version 3.0.0
-------------
NEW:
* The PES algorithm now also considers constraints in single-objective optimization problems
* Added new test problems G01 and SingleObjectiveConstraint for testing single objective optimization with constraints

FIXED:
* Fixed PES algorithm XY tournament selection in all three variants (XY_Discrete, XY_Average, and XY_Average_Discrete)
* Fixed PES algorithm endless loop in tournament selection when using too few parents #41
* Fixed PES algorithm potential endless loop during mutation of parameters with relationships (a warning is now logged when no valid parameter set can be generated) #170
* Fixed PES algorithm discrete recombination producing parameter sets that violate parameter relationships (parameters with a relationship are now inherited from the same parent as their reference parameter) #170
* Fixed PES algorithm mutation of parameters with relationships frequently failing (leaving the offspring unchanged) when the reference parameter moves: if the relationship would otherwise be violated, such a parameter now first follows the shift of its reference parameter #170
* Fixed PES algorithm random start values violating parameter relationships #170
* Fixed test problem DependentParameters having start values that violate its parameter relationship #170
* Fixed PES algorithm potential division by zero when calculating the distance of solutions in the objective space
* Fixed PES algorithm crowding distances of the secondary population accumulating over generations, which caused old and former boundary solutions to be preferred when limiting the size of the secondary population
* Fixed PES algorithm comma strategy in multi-objective mode: parents of the previous generation that were feasible could dominate infeasible children and end up in the secondary population with invalid objective values
* Fixed PES algorithm normally distributed random numbers used for mutation potentially being NaN
* Fixed PES algorithm neighbourhood recombination not using normalized objective differences when calculating distances
* Fixed PES algorithm neighbourhood recombination selecting the parent itself as one of its neighbours while omitting the preceding parent
* Fixed PES algorithm neighbourhood recombination determining the edge solutions of the front (which are only mutated, not recombined) by their position in the parent array instead of by their objective values

CHANGED:
* PES algorithm diversity tournament selection is now only available for multi-objective problems; in single-objective mode it had no effect, since fronts and diversity values only exist in multi-objective mode
* PES algorithm now limits step sizes to a maximum of 1 (the whole scaled value range of a parameter); larger step sizes made the search random and caused most mutations to fall outside the value range
* PES algorithm Rechenberg mutation and the mutation on population level now also keep the minimum step size (previously only Schwefel mutation did), so that step sizes can no longer shrink towards 0
* PES algorithm now also uses a default minimum step size of 0.001 in multi-objective mode (previously 0, i.e. no minimum step size with Schwefel mutation)
* PES algorithm now raises an error if the starting step size is 0 (previously only negative values were rejected, with a step size of 0 no mutation took place)
* PES algorithm now raises an error if populations are activated for a multi-objective problem (e.g. in a loaded settings file) #139
* The start values of optimization parameters are now checked against their relationships, an error is raised if a start value violates the relationship to the preceding parameter #170
* PES algorithm now validates the number of parents used for X/Y and neighbourhood recombination against the number of parents #41
* Upgraded from .NET Framework 4.8 to .NET 10
* Updated BlueM.Wave to v3.1.1

REMOVED:
* Removed the PES option "Worst" for the determination of the population quality in single-objective mode, which had never been implemented and behaved like "Average". Settings files using this option are loaded with "Average" and a warning
* Removed the PES options "Crowding" and "Span" for the determination of the population quality in multi-objective mode and the corresponding code, which was never used because populations are not possible for multi-objective problems #183
 
Version 2.7.0
-------------
NEW:
* Talsim5: the path to the timeseries folder is now guessed automatically and checked before acceptance
* Added NDND test problem
* Added legend checkboxes to monitor diagram

FIXED:
* Fixed Talsim5 database connections sometimes not being closed properly
* Fixed the *Unselect the unchecked solution* button in the selected solutions dialog not working properly when multiple solutions are unchecked

CHANGED:
* Updated TeeChart to v6.2026.11.11
* Updated BlueM.Wave to v2.17.1

REMOVED:
* Removed *Tools - Reset dataset* menu item (has not been needed since v1.8.5)

Version 2.6.0
-------------
NEW:
* Added support for Talsim datasets in Talsim5 database format (select `TALSIM5` as the app) #243

CHANGED:
* Updated Talsim.Engine to v4.1.22
* Updated BlueM.Wave to v2.17.0

REMOVED:
* Removed support for SWMM #231
* Removed support for reading objective functions of type "Values" from OBF files
* Removed deprecated objective functions "NashSutt" and "LnNashSutt" (use "NSE" or "lnNSE" instead)

Version 2.5.0
-------------
NEW:
* Added a new objective function Annual Peak Flow Bias (APFB) after Mizukami et al., 2019 https://hess.copernicus.org/articles/23/2601/2019/

CHANGED:
* Parameter values written to model input files are now padded right instead of left with spaces to avoid issues with some simulation models
* Updated Talsim to v4.1.9
* Update BlueM.Wave to v2.12.3

FIXED:
* Fixed iteration break condition for parameter mutation of dependent parameters

Version 2.4.4
-------------
NEW:
* Added a button for highlighting solutions on mouse hover in the scatterplot matrix #240

Version 2.4.3
-------------
NEW:
* Added the possibility to select a solution by ID #237
FIXED:
* Added number of days to total optimization time output in log
* Added log messages and more information to message box in case of errors when selecting a solution
CHANGED:
* Updated BlueM.Wave to v2.7.1

Version 2.4.2
-------------
NEW:
* BlueM.Sim: added the file extensions YSP, AUA, SMZ, SBF, WTP as part of the dataset
CHANGED:
* Updated Steema.TeeChart to 4.2023.4.18
* Updated BlueM.Wave to v2.6.1
* Updated Talsim-NG Engine to v3.2.29

Version 2.4.1
-------------
NEW:
* Added support for Talsim result files in WBL format #236
FIXED:
* Fixed crash when multiple threads try to write to the log file at the same time
* SensiPlot: allow loading results from a result database #38
CHANGED:
* SensiPlot: increased max. number of allowed steps to 10000 #235
* Updated BlueM.Wave to v2.4.5
* Updated Talsim-NG Engine to v3.2.26

Version 2.4.0
-------------
NEW:
* Talsim: added the file extension "ABZ" as part of the dataset
* Test problems: added a new test problem of the Ackley function
* SensiPlot: added Latin Hypercube Sampling as a method for parameter sampling #228
* SensiPlot: number of optimization parameters that can be varied at the same time is now infinite
FIXED:
* Fix error when trying to load result database #232
* SensiPlot: fix direction of objective functions not being considered when plotting results
* SensiPlot: make scatterplot and custom plot windows usable for SensiPlot
* SensiPlot: fix not being able to select or show selected solutions in the main diagram #206
* SensiPlot: better handling of parameter relationship checks
CHANGED:
* Updated BlueM.Wave to v2.3.1
* Updated Talsim-NG Engine to v3.2.17

Version 2.3.0
-------------
NEW:
* Log messages now have levels (DEBUG, INFO, WARNING, ERROR)
* The log is now always saved to a file in the directory of the dataset
* The settings are now always saved to a file in the directory of the dataset
FIXED:
* A result database is now only created once the optimization actually starts #232
* The path to the dataset is now part of the error message when simulation of start values fails

Version 2.2.0
-------------
FIXED:
* Fixed calculation of objective function lnNSE (logarithmic Nash-Sutcliffe efficiency):
  * Use the average of the logarithmic observed values instead of the logarithm of the average observed value in the equation
  * A small epsilon value of 1% of the average observed values is now added to all values before the logarithmic transform in order to deal with zero values
    See Pushpalatha et al. (2012) DOI:10.1016/j.jhydrol.2011.11.055  
CHANGED:
* Updated BlueM.Wave to v2.2.0

Version 2.1.0
-------------
CHANGED:
* The result database is now always automatically saved in the directory of the dataset 
FIXED:
* Improved error handling when reading TALSIM simulation parameters
* Fixed error occurring when the selected solutions are changed and the custom plot window has not been opened yet

Version 2.0.0
-------------
CHANGED:
* License changed to GPLv3, see file COPYING
FIXED:
* Fixed the setting "Number of threads" not being saved when it is entered by typing

Version 1.11.2
--------------
FIXED:
* Improved error message when failing to read reference series
CHANGED:
* Updated BlueM.Wave to v2.1.1

Version 1.11.1
--------------
FIXED:
* Fixed settings changes in the UI not being applied

Version 1.11.0
--------------
NEW:
* The number of threads to use for multithreaded applications can now be set in the general settings, 
  default is the machine's number of logical processors #229
CHANGED:
* Updated BlueM.Wave to v2.0.0
* Updated Talsim-NG Engine to v3.1.15

Version 1.10.0
--------------
NEW:
* Added a new custom plot window for plotting an optimization parameter against an objective function
CHANGED:
* Updated BlueM.Wave to v1.14.0
* Upgraded to TeeChart Pro version 4.2022.9.26

Version 1.9.3
-------------
NEW:
* Talsim-NG: added file extensions *.RFD, *.IRR and *.GRW for Talsim-NG datasets

Version 1.9.2
-------------
NEW:
* Reference and threshold series may now contain NaN values.
  These and the equivalent nodes in the simulation results are filtered before 
  calculating the objective function values or checking for constraint violations. #226
* Reference and threshold series may now be of any file type readable by BlueM.Wave
FIXED:
* Reference and threshold series are now checked for zero length after cutting to the evaluation period
* Fixed scatterplot axes being scaled to current values even if they are not selected for display
* Added Microsoft.ACE.OLEDB.12.0 as a fallback provider for connecting to the database if Microsoft.Jet.OLEDB.4.0 doesn't work

Version 1.9.1
-------------
CHANGED:
* Talsim-NG: Allow any result file with *.WEL extension to be used in objective functions and constraints
* Updated Talsim-NG Engine to v3.1.12

Version 1.9.0
-------------
NEW:
* New objective function KGE (Kling-Gupta efficiency) for comparing series
* New objective functions NSE (Nash-Sutcliffe efficiency) and lnNSE (logarithmic NSE) for comparing series
* New objective functions MAE (mean absolute error) and MSE (mean squared error) for comparing series
* Added a menu item for opening the release notes
FIXED:
* Fixed optimization settings sometimes not being saved to file correctly
CHANGED:
* Changed keywords for problem definition in OBF and CON files (old keywords still work)
* Changed objective function names in OBF file (old names still work)
* Upgraded to TeeChart Pro version 4.2021.11.2
* Updated BlueM.Wave to v1.11.0, now included as a subfolder
* Updated BlueM.Sim to v0.9.8
REMOVED:
* Removed optimization methods CES and HYBRID #225
* Removed objective function types SKos and Ecology #225
* Removed application S::CAN #37

NOTE: Due to a migration to a different issue tracking system, issue numbers have changed. Old numbers are denoted by BUG, new numbers by #

Version 1.8.10
--------------
CHANGED:
* Updated Wave to v1.10.4 r784
* Updated Talsim-NG Engine to v3.1.6

Version 1.8.9
-------------
FIXED:
* Updated Wave to v1.9.6 r741, fixing errors that could occur while setting the method

Version 1.8.8
-------------
CHANGED:
* Upgraded to .NET Framework 4.8
* Updated Wave to v1.9.5 r740
FIXED:
* NaN values in reference series used for calculating objective functions now produce a proper error message (BUG 747)

Version 1.8.7
-------------
FIXED:
* Ignore empty lines in input files

Version 1.8.6
-------------
FIXED:
* Prevent the user from loading incompatible settings (single-/multiobjective PES)

Version 1.8.5
-------------
CHANGED:
* Simulation applications: simulations of selected solutions are now always carried out in subfolders named "solution_XXXX"
* SensiPlot: if the option "Save individual datasets" is activated, simulations are carried out in subfolders named "sensiplot_XXXX"
* TALSIM-NG: updated engine to v3.1.4.9

Version 1.8.4
-------------
CHANGED:
* TALSIM-NG: updated engine to v3.1.4.8
* TALSIM-NG: internally used simulation end date is no longer reduced by two time steps

CHANGED:
Version 1.8.3
-------------
CHANGED:
* Objective function LnNashSutt now uses a minimum value of avg(Qobs) / 100.0 for both observed and simulated values
  in order to prevent -Infinity as a result of calculating the logarithm of 0.
* TALSIM-NG: updated engine to v3.1.4.5

Version 1.8.2
-------------
CHANGED:
* Format of timestamp output in log is now dd.MM.yyyy HH:mm:ss
* TALSIM-NG: updated engine to v3.1.2.1
* TALSIM-NG: improved error handling and logging
* SensiPlot: added an option for saving the datasets of individual solutions in subfolders
* SensiPlot: minor improvements to interface
* SensiPlot: max number of steps increased to 1000
FIXED:
* SensiPlot: fixed the IDs of solutions not starting at 1
* TALSIM-NG: allow ZIE, PRO and QUA files as part of the dataset
* Enable scroll bars for all tabs in the settings pane

Version 1.8.1
-------------
CHANGED:
* Updated Wave to v1.8.0 r637
* TALSIM-NG: updated sydrodomain.ini and engine to v3.1.1.8
FIXED:
* TALSIM-NG: fix error when reading datasets with aggregate objective functions

Version 1.8.0
-------------
CHANGED:
* Changed the extension of the input file for defining the objective functions from "ZIE" to "OBF"
* TALSIM-NG: updated sydrodomain.ini and engine to v3.1.1.2
FIXED:
* TALSIM-NG: take into consideration that the last timestep in the result files is always two timesteps before the simulation end date
* Added checks and error messages when the evaluation end period of an objective function is later than the simulation end date
* Catch failed evaluations of simulation

Version 1.7.1
-------------
CHANGED:
* Objective function values of functions that are to be maximized are no longer displayed as negative values (BUG 724)
* TALSIM-NG: updated sydrodomain.ini and engine to v3.1.1.1
FIXED:
* TALSIM-NG: support different possible date formats in the ALL file

Version 1.7.0
-------------
NEW:
* Added the logarithmic Nash Sutcliffe efficiency coefficient ("LnNashSutt") as a new objective function for comparing series
* Added a UserSetting "TALSIM_path" for specifying a custom path to talsimw64.exe
* UX improvements for selected solutions:
  * added a button to the main form for showing the selected solutions dialog
  * added a button to the selected solutions dialog for removing solutions from the selection
  * streamlined the button images on the selected solutions dialog
CHANGED:
* Switched target framework to .NET Framework 3.5
* TALSIM-NG:
  * Updated Talsim-NG engine to v3.1.0.3
  * Added file extension *.TEM to dataset list
  * Added support for reading results from *.TEMP.WEL files
* Added support for current values for objective functions of type "Aggregate"
  -> requires a new column "CurValue" in the ZIE input file
* Streamlined namespaces and assembly names
FIXED:
* BlueM.Sim and TALSIM-NG: read only the required series from result files (speed and memory improvement)
* Account for the possibility of negative model parameters when writing to the input files
* Current values of objective functions that should be maximized are now also sign-reversed (BUG 303)
REMOVED:
* Removed compatibility with BlueM.MPC, the development of which has been discontinued

Version 1.6.0
-------------
NEW:
* Added support for the simulation engine Talsim-NG (© SYDRO Consult GmbH, http://www.sydro.de). Talsim-NG engine v3.0.1.6 is included. 
CHANGED:
* Translated the main GUI and all messages related to PES and TALSIM to English
* Updated Wave to v1.6
FIXED:
* When displaying the decision space as a scatterplot matrix and not selecting all optimization parameters for display, 
  any selected solutions were being displayed incorrectly
REMOVED:
* Dropped support for the objective function "IHA-Analysis", IHA-Software no longer included. 
  (Corresponds to dropped support for RVA-files in Wave r332)


Version 1.5 (r1726 - 2011-10)
-----------------------------
Initial Release under the BSD-2 License, see LICENSE.txt for more information.

CHANGED:
* SMUSI no longer included due to licensing terms
* BlueM.Sim updated to v0.9.7
* Various bugfixes and enhancements


Version 1.4 (r1656 - 2009-09)
-----------------------------
NEW:
* New format of the ZIE-file (Objective Functions) (bug 414)
  - Possibility of using simulation result values for objective functions
* The problem description is displayed in the log after loading
* For PES-problems that have 'Schrittweitenvektor' switched on, the Monitor now displays the step size of each parameter separately (bug 374)
CHANGED:
* Simulations are now always carried out in a temporary "Thread_N" folder
  (Exception: simulation of selected solutions for displaying results in Wave)

Version 1.3 (r1523 - 2009-05)
-----------------------------
NEW: 
* Vor der Optimierung werden die Startwerte der Optparameter evaluiert (Bug 147)
* Zielfunktionen unterstützen jetzt Zielgruppen (Bug 256)
* Neue Methode MetaEvo

Version 1.2.4
-------------
* UPDATE: Multithreading wird zentral verwaltet und kann von allen Applikationen genutzt werden. Multithreading kann im Optionsdialog ausgeschaltet werden. (Bug 345)
* CHANGED: UI Redesign

Version 1.2.3
-------------
* NEW: Neue Methode DDS (Dynamically Dimensioned Search)
* UPDATE: SWMM-Anbindung verbessert - Multithreading möglich

Version 1.2.2
-------------
* NEW: Ein Optimierungsergebnis kann jetzt auch im Entscheidungsraum (als Scatterplot-Matrix) dargestellt werden (Bug 375)
* FIXED: Fehler im PES Kern bedingt durch die freie Evaluierungsreihenfolge des Multithreadings behoben

Version 1.2.1
-------------
* Neue Problemklasse EVO.Common.Problem wird überall herumgereicht und definiert das zu lösende Optimierungsproblem (Bug 348)
* Ein eigenes Monitorfenster (Ansicht -> Monitor anzeigen) zeigt den Verlauf des Hypervolumens und der Schrittweite an (Bug 349)

Version 1.2
-----------
* Umstrukturierung mit neuen Projekten EVO.Apps, EVO.Diagramm und EVO.OptResult
* Anzeige des Verlaufs der Schrittweite Dn im Indikatordiagramm

Version 1.1.1
-------------
* Klasse EVO.Common.Individuum ist jetzt Basisklasse wovon neue, spezielle Individuumsklassen erben können (Bug 343)

Version 1.1
-----------
* Evaluierungsläufe (Simulationen) mit BlueM können laufen jetzt in mehreren Threads gleichzeitig ab (Bug 345)

Version 1.0
-----------
* Anfang der Versionierung