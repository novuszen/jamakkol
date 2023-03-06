namespace Jamakkol.Logic
{
    public class AarudamCalcs
    {
        private DataGridView? dataGridView;
        private Form1 _formData;
       // private int prasnaMinutes;
        private int slotStart, slotEnd;
        private string finalAaruda = string.Empty;
        public AarudamCalcs()
        {
            _formData = new Form1();
        }
        public int AarudaCalculate(int prasnaMinutes)
        {
            //prasnaMinutes = int.Parse(_formData.SelectedMinutes);
            //getTimeSlot(prasnaMinutes, out slotStart, out slotEnd);

            switch (prasnaMinutes)
            {
                case int n when (n >= 0 && n <=4):
                    finalAaruda = "Aries";
                    break;
                case int n when (n >= 5 && n <= 9):
                    finalAaruda = "Taurus";
                    break;
                case int n when (n >= 10 && n <= 14):
                    finalAaruda = "Gemini";
                    break;
                case int n when (n >= 15 && n <= 19):
                    finalAaruda = "Cancer";
                    break;
                case int n when (n >= 20 && n <= 24):
                    finalAaruda = "Leo";
                    break;
                case int n when (n >= 25 && n <= 29):
                    finalAaruda = "Virgo";
                    break;
                case int n when (n >= 30 && n <= 34):
                    finalAaruda = "Libra";
                    break;
                case int n when (n >= 35 && n <= 39):
                    finalAaruda = "Scorpio";
                    break;
                case int n when (n >= 40 && n <= 44):
                    finalAaruda = "Sagittarius";
                    break;
                case int n when (n >= 45 && n <= 49):
                    finalAaruda = "Capricorn";
                    break;
                case int n when (n >= 50 && n <= 54):
                    finalAaruda = "Aquarius";
                    break;
                case int n when (n >= 55 && n <= 59):
                    finalAaruda = "Pisces";
                    break;
            }
            return setAarudam(finalAaruda);
        }

        public int setAarudam(string aarudam)
        {
            switch(aarudam)
            {
                case "Aries":
                    //_formData.TextBox1Value = "Aaarudam\n";
                    return 1;
                case "Taurus":
                    //_formData.TextBox2Value = "Aaarudam\n";
                    return 2;
                case "Gemini":
                    //_formData.TextBox3Value = "Aaarudam\n";
                    return 3;
                    break;
                case "Cancer":
                    //_formData.TextBox4Value = "Aaarudam\n";
                    return 4;
                case "Leo":
                    //_formData.TextBox5Value = "Aaarudam\n";
                    return 5;
                case "Virgo":
                    //_formData.TextBox6Value = "Aaarudam\n";
                    return 6;                    
                case "Libra":
                    //_formData.TextBox7Value = "Aaarudam\n";
                    return 7;
                case "Scorpio":
                    //_formData.TextBox8Value = "Aaarudam\n";
                    return 8;
                case "Sagittarius":
                    //_formData.TextBox9Value = "Aaarudam\n";
                    return 9;                    
                case "Capricorn":
                    //_formData.TextBox10Value = "Aaarudam\n";
                    return 10;
                case "Aquarius":
                    //_formData.TextBox11Value = "Aaarudam\n";
                    return 11;
                case "Pisces":
                    //_formData.TextBox12Value = "Aaarudam\n";
                    return 12;
                default: return 0;
            }
        }

        //code not in use but a different way to get timeslots
        //public void getTimeSlot(int inputTime, out int slotStart, out int slotEnd)
        //{
        //        int slotDuration = 5; // the duration of each time slot in minutes
        //        int startTime = 0; // the start time of the first time slot
        //        int endTime = 60; // the end time of the last time slot
        //        int start = 0; // the start time of the corresponding time slot
        //        int end = 0; // the end time of the corresponding time slot

        //        // Find the corresponding time slot for the input time
        //        for (int i = startTime; i < endTime; i += slotDuration)
        //        {
        //            start = i;
        //            end = i + slotDuration;
        //            if (inputTime >= start && inputTime < end)
        //            {
        //                break;
        //            }
        //        }

        //        slotStart = start;
        //        slotEnd = end;
        //        // Print the corresponding time slot
        //        Console.WriteLine("The input time {0}mins belongs to the slot {1}mins to {2}mins.", inputTime, slotStart, slotEnd);
        //    }

    }
}
