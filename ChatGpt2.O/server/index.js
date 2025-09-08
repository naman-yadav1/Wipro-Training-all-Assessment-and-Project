import express from 'express';
import cors from 'cors';
import bodyParser from 'body-parser';
import env from 'dotenv';
import {Configuration, OpenAIApi} from 'openai';

const app = express();

env.config();

// app.use(cors());
app.use(bodyParser.json());

// gunjit
const corsOptions = {
    origin: 'http://localhost:5173', // Allow only requests from this origin
    methods: 'GET,POST', // Allow only these methods
    allowedHeaders: ['Content-Type', 'Authorization'] // Allow only these headers
};
app.use(cors(corsOptions));

// Initialize OpenAI API
const configuration = new Configuration({
    organization: "org-AGBWXx6T5k4OzHGE6smhBApd",
    apiKey: process.env.API_KEY
})
const openai = new OpenAIApi(configuration)


//listening
app.listen("3082", ()=>console.log("listening on port 3082"));


// Dummy route to test
app.get("/", (req, res) =>{
    res.send("Hello World");
});

// Post route for making requests
app.post('/', async (req, res) => {
    const { message } = req.body

    try {
        const response = await openai.createCompletion({
            model: "text-davinci-003",
            prompt: `${message}`,
            max_tokens: 100,
            temperature: 0.5
        });
        res.json({ message: response.data.choices[0].text});
    } catch (e) {
        console.log(e);
        res.status(400).send(e);
    }
});