public class Words {
    public String WordWithLetter(String sentence){
        String[] wordList = new String[]{};
        wordList = sentence.split("[^а-яА-Я0-9]+?");
        String result = "";
        int max = 0, now = 0;
        for (int i = 0; i < wordList.length; i++){
            if (wordList[i].contains("и")){
                String word = wordList[i];
                for(int j = 0; j < word.length(); j++){
                    if (word.charAt(j) == 'и'){
                        now++;
                    }
                }
                if (now >= max){
                    max = now;
                    result = word;
                }
                now = 0;
            }
        }
        return result;
    }
}
