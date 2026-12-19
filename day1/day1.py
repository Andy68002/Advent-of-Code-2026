# Advent of Code Day 1
fileName = 'input.txt'
try:
    inputFile = open(fileName, 'r')
except FileNotFoundError:
    print("could not open {fileName}")

# Read the first line and insert into the list
try:
    ID = int(inputFile.readline())
except TypeError:
    print("first line could not be cast to INT")
numList = [[ID, 1]]
print(numList)

# Create a list of all lines in the text file 
for line in inputFile:
    try:
        number = int(line)
    except TypeError:
        print(f"{line} could not be cast to INT")
    
    foundNumber = False
    for i, row in enumerate(numList):
        if row[0] == number:
            numList[i][1] = numList[i][1] + 1
            foundNumber = True
            break
    if foundNumber == False:
        # Did not find the number in the list, append insert
        numList.append([number, 1])

numList.sort(key=lambda x:x[1], reverse=True)
print(numList)
print(len(numList))
print(f"problem 1: {numList[0][0]} x {numList[1][0]} x {numList[2][0]} = {numList[0][0]*numList[1][0]*numList[2][0]}")
print(f"problem 2: {numList[499][0]} x {numList[498][0]} x {numList[497][0]} = {numList[499][0]*numList[498][0]*numList[497][0]}")

print("end")
